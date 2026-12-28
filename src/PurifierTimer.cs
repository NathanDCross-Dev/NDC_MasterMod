using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace NDC_MasterMod
{
    public class NdcPurifierModApi : IModApi
    {
        public void InitMod(Mod _modInstance)
        {
            ModEvents.GameStartDone.RegisterHandler(OnGameStartDone);
            ModEvents.GameUpdate.RegisterHandler(OnGameUpdate);
            ModEvents.GameShutdown.RegisterHandler(OnGameShutdown);

            try
            {
                new Harmony("com.ndc.mastermod.purifier").PatchAll(Assembly.GetExecutingAssembly());
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] Purifier Harmony patch warning: " + ex.Message);
            }
        }

        private static void OnGameStartDone(ref ModEvents.SGameStartDoneData _data)
        {
            PurifierManager.Load();
        }

        private static void OnGameUpdate(ref ModEvents.SGameUpdateData _data)
        {
            PurifierManager.Update(Time.deltaTime);
        }

        private static void OnGameShutdown(ref ModEvents.SGameShutdownData _data)
        {
            PurifierManager.Save();
        }
    }

    public static class PurifierManager
    {
        private const float RadiusSq = 30f * 30f;
        private static readonly TimeSpan RunDuration = TimeSpan.FromHours(1);
        private static readonly Dictionary<Vector3i, DateTime> ActiveUntilUtc = new Dictionary<Vector3i, DateTime>();
        private static float _tickTimer;
        private static float _saveTimer;

        private static string SavePath => Path.Combine(GameIO.GetSaveGameDir(), "ndc_purifiers.txt");

        public static void HandleBlockChanged(Vector3i pos, BlockValue newVal)
        {
            if (newVal.isair)
            {
                ActiveUntilUtc.Remove(pos);
                return;
            }

            string name = newVal.Block?.GetBlockName();
            if (name == "ndcAirPurifier")
            {
                ActiveUntilUtc[pos] = DateTime.UtcNow + RunDuration;
                Save();
            }
            else if (name == "ndcAirPurifierOff")
            {
                if (ActiveUntilUtc.Remove(pos))
                    Save();
            }
        }

        public static void Update(float dt)
        {
            World world = GameManager.Instance?.World;
            if (world == null || ActiveUntilUtc.Count == 0)
                return;

            _tickTimer += dt;
            _saveTimer += dt;

            if (_tickTimer < 1f)
                return;
            _tickTimer = 0f;

            DateTime now = DateTime.UtcNow;
            BlockValue offBlock = Block.GetBlockValue("ndcAirPurifierOff");
            BlockValue onBlock = Block.GetBlockValue("ndcAirPurifier");
            List<Vector3i> expired = null;

            foreach (KeyValuePair<Vector3i, DateTime> kvp in ActiveUntilUtc)
            {
                Vector3i pos = kvp.Key;
                BlockValue current = world.GetBlock(pos);

                if (current.type != onBlock.type || now >= kvp.Value)
                {
                    if (current.type == onBlock.type)
                    {
                        offBlock.rotation = current.rotation;
                        world.SetBlockRPC(pos, offBlock);
                    }
                    (expired ??= new List<Vector3i>()).Add(pos);
                    continue;
                }

                Vector3 center = pos.ToVector3() + new Vector3(0.5f, 0.5f, 0.5f);
                for (int i = 0; i < world.Players.list.Count; i++)
                {
                    EntityPlayer player = world.Players.list[i];
                    if (player != null && !player.IsDead() && (player.position - center).sqrMagnitude <= RadiusSq)
                    {
                        player.Buffs.AddBuff("buffNdcAirPurifyCleanse");
                    }
                }
            }

            if (expired != null)
            {
                for (int i = 0; i < expired.Count; i++)
                    ActiveUntilUtc.Remove(expired[i]);
                Save();
            }
            else if (_saveTimer >= 30f)
            {
                _saveTimer = 0f;
                Save();
            }
        }

        public static void Save()
        {
            try
            {
                List<string> lines = new List<string>(ActiveUntilUtc.Count);
                foreach (KeyValuePair<Vector3i, DateTime> kvp in ActiveUntilUtc)
                    lines.Add($"{kvp.Key.x},{kvp.Key.y},{kvp.Key.z},{kvp.Value.Ticks}");
                File.WriteAllLines(SavePath, lines);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] Purifier save warning: " + ex.Message);
            }
        }

        public static void Load()
        {
            ActiveUntilUtc.Clear();
            try
            {
                if (!File.Exists(SavePath))
                    return;

                foreach (string line in File.ReadAllLines(SavePath))
                {
                    string[] parts = line.Split(',');
                    if (parts.Length == 4
                        && int.TryParse(parts[0], out int x)
                        && int.TryParse(parts[1], out int y)
                        && int.TryParse(parts[2], out int z)
                        && long.TryParse(parts[3], out long ticks))
                    {
                        ActiveUntilUtc[new Vector3i(x, y, z)] = new DateTime(ticks, DateTimeKind.Utc);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] Purifier load warning: " + ex.Message);
            }
        }
    }

    [HarmonyPatch(typeof(GameManager), "SetBlocksRPC")]
    public static class Patch_Purifier_SetBlocksRPC
    {
        private static FieldInfo _posField;
        private static FieldInfo _blockValueField;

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
                _blockValueField ??= typeof(BlockChangeInfo).GetField("blockValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (_posField == null || _blockValueField == null)
                    return;

                Vector3i pos = (Vector3i)_posField.GetValue(info);
                BlockValue bv = (BlockValue)_blockValueField.GetValue(info);
                PurifierManager.HandleBlockChanged(pos, bv);
            }
        }
    }
}
