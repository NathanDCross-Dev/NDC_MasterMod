using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace NDC_MasterMod
{
    public class NdcMegaClaimModApi : IModApi
    {
        public void InitMod(Mod _modInstance)
        {
            ModEvents.GameStartDone.RegisterHandler(OnGameStartDone);
            ModEvents.GameShutdown.RegisterHandler(OnGameShutdown);
            try
            {
                new Harmony("com.ndc.mastermod.megaclaim").PatchAll(Assembly.GetExecutingAssembly());
                Debug.Log("[NDC_MasterMod] Registered NdcMegaClaimModApi.");
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] MegaClaim Harmony patch warning: " + ex.Message);
            }
        }

        private static void OnGameStartDone(ref ModEvents.SGameStartDoneData _data)
        {
            MegaClaimManager.Load();
        }

        private static void OnGameShutdown(ref ModEvents.SGameShutdownData _data)
        {
            MegaClaimManager.Save();
        }
    }

    public static class MegaClaimManager
    {
        public const int HalfSpan = 175;
        public const int PushSpan = 178;
        public static bool AllowBanditInClaimEvent;
        public static readonly List<Vector3i> Claims = new List<Vector3i>();
        private static string SavePath => Path.Combine(GameIO.GetSaveGameDir(), "ndc_megaclaims.txt");

        public static void HandleBlockChanged(Vector3i pos, BlockValue newVal)
        {
            string name = newVal.isair ? null : newVal.Block?.GetBlockName();
            if (name == "ndcMegaClaimBlock")
            {
                if (!Claims.Contains(pos))
                {
                    Claims.Add(pos);
                    Save();
                    Debug.Log($"[NDC_MasterMod] Added ndcMegaClaimBlock at {pos.x},{pos.y},{pos.z} (total={Claims.Count}).");
                }
            }
            else if (Claims.Remove(pos))
            {
                Save();
                Debug.Log($"[NDC_MasterMod] Removed ndcMegaClaimBlock at {pos.x},{pos.y},{pos.z} (total={Claims.Count}).");
            }
        }

        public static bool IsStalkerFamily(Entity entity)
        {
            string cls = entity?.EntityClass?.entityClassName;
            return !string.IsNullOrEmpty(cls)
                && cls.IndexOf("stalker", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool IsTurnedSurvivor(Entity entity)
        {
            string cls = entity?.EntityClass?.entityClassName;
            return !string.IsNullOrEmpty(cls)
                && cls.StartsWith("ndcTurned", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsNdcBanditFamily(Entity entity)
        {
            string cls = entity?.EntityClass?.entityClassName;
            return !string.IsNullOrEmpty(cls)
                && cls.IndexOf("ndcBandits", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool CanBypassClaimBoundary(Entity entity)
        {
            if (entity == null) return true;
            if (IsStalkerFamily(entity) || IsTurnedSurvivor(entity)) return true;
            if (IsNdcBanditFamily(entity))
            {
                if (AllowBanditInClaimEvent) return true;
                string cls = entity.EntityClass?.entityClassName ?? "";
                if (cls.IndexOf("ndcBanditEvent", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        public static bool TryGetContainingClaim(Vector3 worldPos, out Vector3i claim)
        {
            int x = Mathf.FloorToInt(worldPos.x);
            int z = Mathf.FloorToInt(worldPos.z);
            for (int i = 0; i != Claims.Count; i++)
            {
                Vector3i c = Claims[i];
                if (HalfSpan >= Math.Abs(x - c.x) && HalfSpan >= Math.Abs(z - c.z))
                {
                    claim = c;
                    return true;
                }
            }
            claim = Vector3i.zero;
            return false;
        }

        public static bool TryPushOutsideClaim(World world, Entity entity, bool isInitialSpawn)
        {
            if (!isInitialSpawn) return true;
            if (world == null || entity == null || Claims.Count == 0) return true;
            if (!(entity is EntityEnemy) && !IsNdcBanditFamily(entity)) return true;
            if (CanBypassClaimBoundary(entity)) return true;
            if (!TryGetContainingClaim(entity.position, out Vector3i claim)) return true;

            int x = Mathf.FloorToInt(entity.position.x);
            int z = Mathf.FloorToInt(entity.position.z);
            int dx = x - claim.x;
            int dz = z - claim.z;
            int newX = x;
            int newZ = z;
            if (Math.Abs(dx) >= Math.Abs(dz))
                newX = claim.x + (dx >= 0 ? PushSpan : -PushSpan);
            else
                newZ = claim.z + (dz >= 0 ? PushSpan : -PushSpan);

            int groundY = world.GetHeight(newX, newZ) + 1;
            entity.SetPosition(new Vector3(newX + 0.5f, groundY, newZ + 0.5f));
            return true;
        }
        public static void Save()
        {
            try
            {
                List<string> lines = new List<string>(Claims.Count);
                for (int i = 0; i != Claims.Count; i++)
                    lines.Add($"{Claims[i].x},{Claims[i].y},{Claims[i].z}");
                File.WriteAllLines(SavePath, lines);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] MegaClaim save warning: " + ex.Message);
            }
        }

        public static void Load()
        {
            Claims.Clear();
            try
            {
                if (!File.Exists(SavePath))
                {
                    Debug.Log("[NDC_MasterMod] No ndc_megaclaims.txt found yet at: " + SavePath);
                    return;
                }
                foreach (string line in File.ReadAllLines(SavePath))
                {
                    string[] p = line.Split(',');
                    if (p.Length == 3 && int.TryParse(p[0], out int x) && int.TryParse(p[1], out int y) && int.TryParse(p[2], out int z))
                    {
                        Claims.Add(new Vector3i(x, y, z));
                    }
                }
                Debug.Log($"[NDC_MasterMod] Loaded {Claims.Count} mega claim(s) from {SavePath}.");
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] MegaClaim load warning: " + ex.Message);
            }
        }
    }

    [HarmonyPatch(typeof(GameManager), "SetBlocksRPC")]
    public static class Patch_MegaClaim_SetBlocksRPC
    {
        private static FieldInfo _posField;
        private static FieldInfo _bvField;

        public static void Postfix(List<BlockChangeInfo> _changes)
        {
            if (_changes == null) return;
            if (_posField == null || _bvField == null)
            {
                foreach (FieldInfo f in typeof(BlockChangeInfo).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (_posField == null && f.FieldType == typeof(Vector3i)) _posField = f;
                    else if (_bvField == null && f.FieldType == typeof(BlockValue)) _bvField = f;
                }
            }
            if (_posField == null || _bvField == null) return;

            for (int i = 0; i != _changes.Count; i++)
            {
                BlockChangeInfo info = _changes[i];
                if (info == null) continue;
                object rawPos = _posField.GetValue(info);
                object rawBv = _bvField.GetValue(info);
                if (rawPos is Vector3i pos && rawBv is BlockValue bv)
                {
                    MegaClaimManager.HandleBlockChanged(pos, bv);
                }
            }
        }
    }

    [HarmonyPatch(typeof(World), "SpawnEntityInWorld")]
    public static class Patch_MegaClaim_SpawnEntityInWorld
    {
        public static bool Prefix(World __instance, Entity _entity)
        {
            ConnectionManager conn = SingletonMonoBehaviour<ConnectionManager>.Instance;
            if (conn == null || !conn.IsServer || __instance == null || _entity == null) return true;
            return MegaClaimManager.TryPushOutsideClaim(__instance, _entity, true);
        }
    }

    [HarmonyPatch(typeof(World), "TickEntities")]
    public static class Patch_MegaClaim_TickEntities
    {
        public static void Postfix(World __instance)
        {
            return;
        }
    }

    [HarmonyPatch(typeof(TileEntityComposite), "UpdateTick")]
    public static class Patch_MegaClaim_CleanOrphanCompositeTE
    {
        public static bool Prefix(TileEntityComposite __instance, World _world)
        {
            if (__instance == null || _world == null) return false;
            Vector3i pos = __instance.ToWorldPos();
            BlockValue bv = _world.GetBlock(pos);
            if (!(bv.Block is BlockCompositeTileEntity))
            {
                Chunk chunk = _world.GetChunkFromWorldPos(pos) as Chunk;
                if (chunk != null)
                {
                    chunk.RemoveTileEntityAt<TileEntity>(_world, pos);
                    chunk.isModified = true;
                }
                return false;
            }
            return true;
        }
    }
}