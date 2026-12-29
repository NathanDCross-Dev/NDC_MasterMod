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
                }
            }
            else if (Claims.Remove(pos))
            {
                Save();
            }
        }

        public static bool IsInsideMegaClaim(Vector3 worldPos)
        {
            int x = Mathf.FloorToInt(worldPos.x);
            int z = Mathf.FloorToInt(worldPos.z);
            for (int i = 0; i < Claims.Count; i++)
            {
                Vector3i c = Claims[i];
                if (Math.Abs(x - c.x) <= HalfSpan && Math.Abs(z - c.z) <= HalfSpan)
                    return true;
            }
            return false;
        }

        public static void Save()
        {
            try
            {
                List<string> lines = new List<string>(Claims.Count);
                for (int i = 0; i < Claims.Count; i++)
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
                    return;
                foreach (string line in File.ReadAllLines(SavePath))
                {
                    string[] p = line.Split(',');
                    if (p.Length == 3
                        && int.TryParse(p[0], out int x)
                        && int.TryParse(p[1], out int y)
                        && int.TryParse(p[2], out int z))
                    {
                        Claims.Add(new Vector3i(x, y, z));
                    }
                }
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
            if (_changes == null)
                return;
            for (int i = 0; i < _changes.Count; i++)
            {
                BlockChangeInfo info = _changes[i];
                if (info == null)
                    continue;
                _posField ??= typeof(BlockChangeInfo).GetField("pos", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                _bvField ??= typeof(BlockChangeInfo).GetField("blockValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (_posField == null || _bvField == null)
                    return;
                MegaClaimManager.HandleBlockChanged((Vector3i)_posField.GetValue(info), (BlockValue)_bvField.GetValue(info));
            }
        }
    }

    [HarmonyPatch(typeof(World), "SpawnEntityInWorld")]
    public static class Patch_MegaClaim_SpawnEntityInWorld
    {
        public static bool Prefix(Entity _entity)
        {
            ConnectionManager conn = SingletonMonoBehaviour<ConnectionManager>.Instance;
            if (conn == null || !conn.IsServer || _entity == null)
                return true;

            if (!(_entity is EntityEnemy))
                return true;

            string entityName = EntityClass.GetEntityClassName(_entity.entityClass);
            if (!string.IsNullOrEmpty(entityName)
                && entityName.IndexOf("Stalker", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            return !MegaClaimManager.IsInsideMegaClaim(_entity.position);
        }
    }
}
