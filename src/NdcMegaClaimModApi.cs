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
            if (string.Equals(name, "ndcMegaClaimBlock", StringComparison.OrdinalIgnoreCase))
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

        public static bool IsClaimOwnerOrAlly(Vector3i claimPos, PersistentPlayerData actor)
        {
            if (actor == null) return false;
            World world = GameManager.Instance?.World;
            if (world == null) return false;

            object te = world.GetTileEntity(claimPos);
            if (te == null) return true;

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            Type teType = te.GetType();
            object ownerId = teType.GetProperty("Owner", flags)?.GetValue(te)
                          ?? teType.GetField("owner", flags)?.GetValue(te)
                          ?? teType.GetField("Owner", flags)?.GetValue(te);
            if (ownerId == null) return true;
            if (ownerId.Equals(actor.PrimaryId)) return true;

            object ppMgr = GameManager.Instance.persistentPlayers;
            MethodInfo getPlayer = ppMgr?.GetType().GetMethod("GetPlayerData", flags, null, new[] { ownerId.GetType() }, null);
            object ownerData = getPlayer?.Invoke(ppMgr, new[] { ownerId });
            if (ownerData == null) return false;

            object acl = ownerData.GetType().GetField("ACL", flags)?.GetValue(ownerData)
                      ?? ownerData.GetType().GetProperty("ACL", flags)?.GetValue(ownerData);
            MethodInfo contains = acl?.GetType().GetMethod("Contains", flags);
            if (contains != null && contains.Invoke(acl, new object[] { actor.PrimaryId }) is bool isAlly)
                return isAlly;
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

            int groundY = world.GetHeight(newX, newZ);
            float spawnY = groundY > 1 ? groundY + 1 : entity.position.y + 1f;
            entity.SetPosition(new Vector3(newX + 0.5f, spawnY, newZ + 0.5f));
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
    [HarmonyPatch]
    public static class Patch_MegaClaim_OnBlockAdded
    {
        static MethodBase TargetMethod()
        {
            foreach (MethodInfo mi in typeof(Block).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (mi.Name != "OnBlockAdded") continue;
                ParameterInfo[] ps = mi.GetParameters();
                if (ps.Length >= 4 && ps[2].ParameterType == typeof(Vector3i) && ps[3].ParameterType == typeof(BlockValue))
                    return mi;
            }
            return null;
        }

        public static void Postfix(Vector3i _blockPos, BlockValue _blockValue)
        {
            ConnectionManager conn = SingletonMonoBehaviour<ConnectionManager>.Instance;
            if (conn == null || !conn.IsServer) return;
            MegaClaimManager.HandleBlockChanged(_blockPos, _blockValue);
        }
    }

    [HarmonyPatch]
    public static class Patch_MegaClaim_OnBlockRemoved
    {
        static MethodBase TargetMethod()
        {
            foreach (MethodInfo mi in typeof(Block).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (mi.Name != "OnBlockRemoved") continue;
                ParameterInfo[] ps = mi.GetParameters();
                if (ps.Length >= 4 && ps[2].ParameterType == typeof(Vector3i) && ps[3].ParameterType == typeof(BlockValue))
                    return mi;
            }
            return null;
        }

        public static void Postfix(Vector3i _blockPos)
        {
            ConnectionManager conn = SingletonMonoBehaviour<ConnectionManager>.Instance;
            if (conn == null || !conn.IsServer) return;
            MegaClaimManager.HandleBlockChanged(_blockPos, BlockValue.Air);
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

    [HarmonyPatch]
    public static class Patch_MegaClaim_BlockQuestReset
    {
        static MethodBase TargetMethod()
        {
            foreach (MethodInfo mi in typeof(DynamicPrefabDecorator).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                if (mi.Name == "ValidPrefabForQuest")
                    return mi;
            }
            return null;
        }

        public static bool Prefix(PrefabInstance _prefab, ref bool __result)
        {
            if (_prefab == null || MegaClaimManager.Claims.Count == 0) return true;
            Vector3 center = new Vector3(
                _prefab.boundingBoxPosition.x + (_prefab.boundingBoxSize.x * 0.5f),
                _prefab.boundingBoxPosition.y,
                _prefab.boundingBoxPosition.z + (_prefab.boundingBoxSize.z * 0.5f));
            if (MegaClaimManager.TryGetContainingClaim(center, out _))
            {
                __result = false;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch]
    public static class Patch_MegaClaim_BlockNonAllyPlace
    {
        static MethodBase TargetMethod()
        {
            foreach (MethodInfo mi in typeof(World).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (mi.Name == "CanPlaceBlockAt")
                    return mi;
            }
            return null;
        }

        public static bool Prefix(Vector3i _blockPos, PersistentPlayerData _persistentPlayerData, ref bool __result)
        {
            if (MegaClaimManager.Claims.Count == 0) return true;
            if (!MegaClaimManager.TryGetContainingClaim(_blockPos.ToVector3(), out Vector3i claim))
                return true;

            __result = MegaClaimManager.IsClaimOwnerOrAlly(claim, _persistentPlayerData);
            return false;
        }
    }

    [HarmonyPatch]
    public static class Patch_MegaClaim_HardnessOverride
    {
        static MethodBase TargetMethod()
        {
            foreach (MethodInfo mi in typeof(World).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (mi.Name == "GetLandProtectionHardnessModifier")
                    return mi;
            }
            return null;
        }

        public static bool Prefix(Vector3i _blockPos, EntityAlive _entityFocusing, PersistentPlayerData _persistentPlayerData, ref float __result)
        {
            if (MegaClaimManager.Claims.Count == 0) return true;
            if (!MegaClaimManager.TryGetContainingClaim(_blockPos.ToVector3(), out Vector3i claim))
                return true;

            if (MegaClaimManager.IsClaimOwnerOrAlly(claim, _persistentPlayerData))
            {
                __result = 1f;
                return false;
            }

            int mult = GameStats.GetInt(EnumGameStats.LandClaimOnlineDurabilityModifier);
            __result = mult > 0 ? mult : 32f;
            return false;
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