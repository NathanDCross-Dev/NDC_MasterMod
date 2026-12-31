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
        [ThreadStatic]
        internal static bool InBoundaryAdjust;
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

        public static bool IsTownSpawn(Entity entity)
        {
            string cls = entity?.EntityClass?.entityClassName;
            return !string.IsNullOrEmpty(cls)
                && cls.IndexOf("ndcTownSpawns", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool IsNdcBanditFamily(Entity entity)
        {
            string cls = entity?.EntityClass?.entityClassName;
            return !string.IsNullOrEmpty(cls)
                && (cls.IndexOf("ndcBandits", StringComparison.OrdinalIgnoreCase) >= 0
                    || cls.IndexOf("ndcBanditEvent", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public static bool IsMarauderUnit(Entity entity)
        {
            if (entity == null) return false;
            string cls = entity.EntityClass?.entityClassName ?? string.Empty;
            if (cls.StartsWith("marCorpse", StringComparison.OrdinalIgnoreCase)) return false;
            if (cls.StartsWith("marHire", StringComparison.OrdinalIgnoreCase)) return false;

            try
            {
                if (entity.EntityClass != null)
                {
                    if (entity.EntityClass.Tags.Test_AnySet(FastTags<TagGroup.Global>.Parse("marhire,marcorpse")))
                        return false;
                    if (entity.EntityClass.Tags.Test_AnySet(FastTags<TagGroup.Global>.Parse("marauder,marauders,bandit,bandits")))
                        return true;
                }
            }
            catch
            {
            }
            return cls.StartsWith("mar", StringComparison.OrdinalIgnoreCase);
        }

        public static bool CanBypassClaimBoundary(Entity entity)
        {
            if (entity == null) return true;
            if (entity is EntityPlayer || entity is EntityTrader || entity is EntityVehicle || entity is EntityDrone)
                return true;
            if (IsStalkerFamily(entity)
                || IsTurnedSurvivor(entity)
                || IsTownSpawn(entity))
            {
                return true;
            }
            if (IsNdcBanditFamily(entity) || IsMarauderUnit(entity))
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

        public static Vector3 ComputePerimeterPosition(World world, Vector3 insidePos, Vector3i claim)
        {
            int x = Mathf.FloorToInt(insidePos.x);
            int z = Mathf.FloorToInt(insidePos.z);
            int dx = x - claim.x;
            int dz = z - claim.z;
            int newX = x;
            int newZ = z;
            if (Math.Abs(dx) >= Math.Abs(dz))
                newX = claim.x + (dx >= 0 ? PushSpan : -PushSpan);
            else
                newZ = claim.z + (dz >= 0 ? PushSpan : -PushSpan);

            int groundY = world != null ? world.GetHeight(newX, newZ) : Mathf.FloorToInt(insidePos.y);
            float spawnY = groundY > 1 ? groundY + 1 : insidePos.y + 1f;
            return new Vector3(newX + 0.5f, spawnY, newZ + 0.5f);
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

        public static bool ShouldPushEntity(Entity entity)
        {
            if (entity == null || Claims.Count == 0) return false;
            if (CanBypassClaimBoundary(entity)) return false;
            return (entity is EntityEnemy)
                || (entity is EntitySurvivor)
                || IsNdcBanditFamily(entity)
                || IsMarauderUnit(entity);
        }

        public static bool TryPushOutsideClaim(World world, Entity entity, bool isInitialSpawn)
        {
            if (!isInitialSpawn || world == null || !ShouldPushEntity(entity)) return true;
            if (!TryGetContainingClaim(entity.position, out Vector3i claim)) return true;

            Vector3 outside = ComputePerimeterPosition(world, entity.position, claim);
            InBoundaryAdjust = true;
            try
            {
                entity.SetPosition(outside);
            }
            finally
            {
                InBoundaryAdjust = false;
            }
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

        public static void Postfix(Vector3i __2, BlockValue __3)
        {
            ConnectionManager conn = SingletonMonoBehaviour<ConnectionManager>.Instance;
            if (conn == null || !conn.IsServer) return;
            MegaClaimManager.HandleBlockChanged(__2, __3);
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

        public static void Postfix(Vector3i __2)
        {
            ConnectionManager conn = SingletonMonoBehaviour<ConnectionManager>.Instance;
            if (conn == null || !conn.IsServer) return;
            MegaClaimManager.HandleBlockChanged(__2, BlockValue.Air);
        }
    }

    [HarmonyPatch(typeof(World), "SpawnEntityInWorld")]
    public static class Patch_MegaClaim_SpawnEntityInWorld
    {
        public static bool Prefix(World __instance, Entity __0)
        {
            ConnectionManager conn = SingletonMonoBehaviour<ConnectionManager>.Instance;
            if (conn == null || !conn.IsServer || __instance == null || __0 == null) return true;
            return MegaClaimManager.TryPushOutsideClaim(__instance, __0, true);
        }
    }

    [HarmonyPatch]
    public static class Patch_MegaClaim_BlockTeleportInside
    {
        static MethodBase TargetMethod()
        {
            foreach (MethodInfo mi in typeof(Entity).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (mi.Name != "SetPosition") continue;
                ParameterInfo[] ps = mi.GetParameters();
                if (ps.Length >= 1 && ps[0].ParameterType == typeof(Vector3))
                    return mi;
            }
            return null;
        }

        public static void Prefix(Entity __instance, ref Vector3 __0)
        {
            if (MegaClaimManager.InBoundaryAdjust) return;
            ConnectionManager conn = SingletonMonoBehaviour<ConnectionManager>.Instance;
            if (conn == null || !conn.IsServer) return;
            if (!MegaClaimManager.ShouldPushEntity(__instance)) return;
            if (!MegaClaimManager.TryGetContainingClaim(__0, out Vector3i claim)) return;

            World world = GameManager.Instance?.World;
            __0 = MegaClaimManager.ComputePerimeterPosition(world, __0, claim);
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

        public static bool Prefix(PrefabInstance __1, ref bool __result)
        {
            if (__1 == null || MegaClaimManager.Claims.Count == 0) return true;
            Vector3 center = new Vector3(
                __1.boundingBoxPosition.x + (__1.boundingBoxSize.x * 0.5f),
                __1.boundingBoxPosition.y,
                __1.boundingBoxPosition.z + (__1.boundingBoxSize.z * 0.5f));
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

        public static bool Prefix(Vector3i __0, PersistentPlayerData __1, ref bool __result)
        {
            if (MegaClaimManager.Claims.Count == 0) return true;
            if (!MegaClaimManager.TryGetContainingClaim(__0.ToVector3(), out Vector3i claim))
                return true;

            __result = MegaClaimManager.IsClaimOwnerOrAlly(claim, __1);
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

        public static bool Prefix(Vector3i __0, EntityAlive __1, PersistentPlayerData __2, ref float __result)
        {
            if (MegaClaimManager.Claims.Count == 0) return true;
            if (!MegaClaimManager.TryGetContainingClaim(__0.ToVector3(), out Vector3i claim))
                return true;

            if (MegaClaimManager.IsClaimOwnerOrAlly(claim, __2))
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
        public static bool Prefix(TileEntityComposite __instance, World __0)
        {
            if (__instance == null || __0 == null) return false;
            Vector3i pos = __instance.ToWorldPos();
            BlockValue bv = __0.GetBlock(pos);
            if (!(bv.Block is BlockCompositeTileEntity))
            {
                Chunk chunk = __0.GetChunkFromWorldPos(pos) as Chunk;
                if (chunk != null)
                {
                    chunk.RemoveTileEntityAt<TileEntity>(__0, pos);
                    chunk.isModified = true;
                }
                return false;
            }
            return true;
        }
    }
}