using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using UnityEngine;

namespace NdcMasterMod
{
    public enum HazardType
    {
        Fire,
        Infection,
        Cold,
        Radiation,
        Acid,
        Suffocation,
        Heated
    }

    public class NdcModApi : IModApi
    {
        public void InitMod(Mod _modInstance)
        {
            var harmony = new Harmony("com.ndc.mastermod");
            harmony.PatchAll();
            ModEvents.GameUpdate.RegisterHandler(HazardManager.OnGameUpdate);
            ModEvents.GameStartDone.RegisterHandler(HazardManager.LoadState);
            ModEvents.GameShutdown.RegisterHandler(HazardManager.SaveState);
        }
    }

    public static class HazardManager
    {
        public static readonly Dictionary<Vector3i, HazardType> TrackedWater = new Dictionary<Vector3i, HazardType>();
        public static readonly Dictionary<Vector3i, HazardType> TrackedAir = new Dictionary<Vector3i, HazardType>();

        private static readonly Dictionary<string, HazardType> WaterTriggerBlocks = new Dictionary<string, HazardType>
        {
            { "ndcWaterWhitePhosphorus", HazardType.Fire },
            { "ndcWaterDiseaseRiddled", HazardType.Infection },
            { "ndcWaterFreezing", HazardType.Cold },
            { "ndcWaterRadioactive", HazardType.Radiation },
            { "ndcWaterIndustrialRunoff", HazardType.Acid },
            { "ndcWaterBoiling", HazardType.Heated }
        };

        private static readonly Dictionary<string, HazardType> AirTriggerBlocks = new Dictionary<string, HazardType>
        {
            { "ndcAirPyrophoricVapor", HazardType.Fire },
            { "ndcAirBioaerosolCloud", HazardType.Infection },
            { "ndcAirLiquidNitrogenVapor", HazardType.Cold },
            { "ndcAirRadonGas", HazardType.Radiation },
            { "ndcAirSulfuricGas", HazardType.Acid },
            { "ndcAirCarbonDioxide", HazardType.Suffocation },
            { "ndcAirSuperheatedSteam", HazardType.Heated }
        };

        public static readonly Dictionary<HazardType, string> HazardBuffs = new Dictionary<HazardType, string>
        {
            { HazardType.Fire, "buffBurningEnvironment" },
            { HazardType.Infection, "buffInfectionCatch" },
            { HazardType.Cold, "buffElementFreezing" },
            { HazardType.Radiation, "buffRadiation03" },
            { HazardType.Acid, "buffNdcAcidBurn" },
            { HazardType.Suffocation, "buffNdcSuffocation" },
            { HazardType.Heated, "buffNdcDesertHeat" }
        };

        public static readonly Dictionary<HazardType, string> HazardParticles = new Dictionary<HazardType, string>
        {
            { HazardType.Fire, "ember_pile" },
            { HazardType.Infection, "smoke" },
            { HazardType.Cold, "smoke" },
            { HazardType.Radiation, "smoke" },
            { HazardType.Acid, "smoke" },
            { HazardType.Suffocation, "smoke" },
            { HazardType.Heated, "hotembers" }
        };

        public static readonly Dictionary<string, HazardType> FilledLeadBuckets = new Dictionary<string, HazardType>
        {
            { "itemNdcLeadBucketWhitePhosphorus", HazardType.Fire },
            { "itemNdcLeadBucketDiseaseRiddled", HazardType.Infection },
            { "itemNdcLeadBucketFreezing", HazardType.Cold },
            { "itemNdcLeadBucketRadioactive", HazardType.Radiation },
            { "itemNdcLeadBucketIndustrialRunoff", HazardType.Acid },
            { "itemNdcLeadBucketBoiling", HazardType.Heated }
        };

        public static readonly Dictionary<HazardType, string> BucketByHazard = new Dictionary<HazardType, string>
        {
            { HazardType.Fire, "itemNdcLeadBucketWhitePhosphorus" },
            { HazardType.Infection, "itemNdcLeadBucketDiseaseRiddled" },
            { HazardType.Cold, "itemNdcLeadBucketFreezing" },
            { HazardType.Radiation, "itemNdcLeadBucketRadioactive" },
            { HazardType.Acid, "itemNdcLeadBucketIndustrialRunoff" },
            { HazardType.Heated, "itemNdcLeadBucketBoiling" }
        };

        private static readonly Vector3i[] SpreadOffsets = new Vector3i[]
        {
            new Vector3i(1, 0, 0),
            new Vector3i(-1, 0, 0),
            new Vector3i(0, 0, 1),
            new Vector3i(0, 0, -1),
            new Vector3i(0, -1, 0)
        };

        private static float _tickTimer;
        private static float _particleTimer;
        private static float _saveTimer;

        private static string SaveFilePath => Path.Combine(GameIO.GetSaveGameDir(), "ndc_hazards.txt");

        public static void LoadState()
        {
            TrackedWater.Clear();
            TrackedAir.Clear();
            if (!File.Exists(SaveFilePath)) return;

            foreach (string rawLine in File.ReadAllLines(SaveFilePath))
            {
                string[] parts = rawLine.Split(',');
                if (parts.Length != 5) continue;
                if (!int.TryParse(parts[1], out int x) ||
                    !int.TryParse(parts[2], out int y) ||
                    !int.TryParse(parts[3], out int z) ||
                    !Enum.TryParse(parts[4], out HazardType hazard))
                    continue;

                Vector3i pos = new Vector3i(x, y, z);
                if (parts[0] == "W") TrackedWater[pos] = hazard;
                else if (parts[0] == "A") TrackedAir[pos] = hazard;
            }
        }

        public static void SaveState()
        {
            List<string> lines = new List<string>(TrackedWater.Count + TrackedAir.Count);
            foreach (KeyValuePair<Vector3i, HazardType> kv in TrackedWater)
                lines.Add($"W,{kv.Key.x},{kv.Key.y},{kv.Key.z},{kv.Value}");
            foreach (KeyValuePair<Vector3i, HazardType> kv in TrackedAir)
                lines.Add($"A,{kv.Key.x},{kv.Key.y},{kv.Key.z},{kv.Value}");
            File.WriteAllLines(SaveFilePath, lines);
        }

        public static bool TryRegisterPlacedTrigger(Vector3i pos, string blockName)
        {
            if (WaterTriggerBlocks.TryGetValue(blockName, out HazardType waterType))
            {
                TrackedWater[pos] = waterType;
                ReplaceWithAirAndWater(pos, true);
                return true;
            }
            if (AirTriggerBlocks.TryGetValue(blockName, out HazardType airType))
            {
                TrackedAir[pos] = airType;
                ReplaceWithAirAndWater(pos, false);
                return true;
            }
            return false;
        }

        public static void ReplaceWithAirAndWater(Vector3i pos, bool fillWater)
        {
            World world = GameManager.Instance?.World;
            if (world == null) return;

            List<BlockChangeInfo> changes = new List<BlockChangeInfo>
            {
                new BlockChangeInfo(pos, BlockValue.Air, false, true)
            };
            world.SetBlocksRPC(changes);

            if (fillWater && world.GetChunkFromWorldPos(pos) is Chunk chunk)
            {
                chunk.SetWater(World.toBlockXZ(pos.x), pos.y, World.toBlockXZ(pos.z), WaterValue.Full);
            }
        }

        public static bool TryScoopWithLeadBucket(Vector3i pos, out string filledBucketItem)
        {
            filledBucketItem = null;
            if (!TrackedWater.TryGetValue(pos, out HazardType hazard)) return false;
            if (!BucketByHazard.TryGetValue(hazard, out filledBucketItem)) return false;

            World world = GameManager.Instance?.World;
            if (world?.GetChunkFromWorldPos(pos) is Chunk chunk)
            {
                chunk.SetWater(World.toBlockXZ(pos.x), pos.y, World.toBlockXZ(pos.z), WaterValue.Empty);
            }
            TrackedWater.Remove(pos);
            return true;
        }

        public static int PurifyAirNear(Vector3 center, int availableCharcoal, float radius = 3.0f)
        {
            if (availableCharcoal <= 0) return 0;
            List<Vector3i> toRemove = new List<Vector3i>();
            float rSq = radius * radius;

            foreach (KeyValuePair<Vector3i, HazardType> kv in TrackedAir)
            {
                if (toRemove.Count >= availableCharcoal) break;
                Vector3 cellCenter = kv.Key.ToVector3() + new Vector3(0.5f, 0.5f, 0.5f);
                if ((cellCenter - center).sqrMagnitude <= rSq)
                    toRemove.Add(kv.Key);
            }

            foreach (Vector3i pos in toRemove)
                TrackedAir.Remove(pos);

            return toRemove.Count;
        }

        public static void OnGameUpdate()
        {
            if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer) return;
            World world = GameManager.Instance?.World;
            if (world == null) return;

            float dt = Time.deltaTime;
            _tickTimer += dt;
            _particleTimer += dt;
            _saveTimer += dt;

            if (_tickTimer >= 0.5f)
            {
                _tickTimer = 0f;
                TickWaterPropagationAndCleanup(world);
                TickPlayerHazards(world);
            }

            if (_particleTimer >= 2.0f)
            {
                _particleTimer = 0f;
                SpawnNearbyParticles(world);
            }

            if (_saveTimer >= 30.0f)
            {
                _saveTimer = 0f;
                SaveState();
            }
        }

                private static void TickWaterPropagationAndCleanup(World world)
        {
            List<Vector3i> dried = new List<Vector3i>();
            List<KeyValuePair<Vector3i, HazardType>> additions = new List<KeyValuePair<Vector3i, HazardType>>();

            foreach (KeyValuePair<Vector3i, HazardType> kv in TrackedWater)
            {
                if (!(world.GetChunkFromWorldPos(kv.Key) is Chunk chunk))
                {
                    dried.Add(kv.Key);
                    continue;
                }

                int mass = chunk.GetWater(World.toBlockXZ(kv.Key.x), kv.Key.y, World.toBlockXZ(kv.Key.z)).GetMass();
                if (mass <= 0)
                {
                    dried.Add(kv.Key);
                    continue;
                }

                for (int i = 0; i < SpreadOffsets.Length; i++)
                {
                    Vector3i nPos = kv.Key + SpreadOffsets[i];
                    if (TrackedWater.ContainsKey(nPos)) continue;

                    if (world.GetChunkFromWorldPos(nPos) is Chunk nChunk)
                    {
                        int nMass = nChunk.GetWater(World.toBlockXZ(nPos.x), nPos.y, World.toBlockXZ(nPos.z)).GetMass();
                        if (nMass > 0)
                        {
                            additions.Add(new KeyValuePair<Vector3i, HazardType>(nPos, kv.Value));
                        }
                    }
                }
            }

            for (int i = 0; i < dried.Count; i++)
                TrackedWater.Remove(dried[i]);

            for (int i = 0; i < additions.Count; i++)
            {
                if (!TrackedWater.ContainsKey(additions[i].Key))
                    TrackedWater[additions[i].Key] = additions[i].Value;
            }
        }

        private static void TickPlayerHazards(World world)
        {
            const float airRadiusSq = 2.5f * 2.5f;

            foreach (EntityPlayer player in world.Players.list)
            {
                if (player == null || player.IsDead()) continue;
                Vector3 pPos = player.position;
                Vector3i feetBlock = new Vector3i(pPos);

                if (TrackedWater.TryGetValue(feetBlock, out HazardType wHazard))
                    player.Buffs.AddBuff(HazardBuffs[wHazard]);

                foreach (KeyValuePair<Vector3i, HazardType> kv in TrackedAir)
                {
                    Vector3 cellCenter = kv.Key.ToVector3() + new Vector3(0.5f, 0.5f, 0.5f);
                    if ((cellCenter - pPos).sqrMagnitude <= airRadiusSq)
                        player.Buffs.AddBuff(HazardBuffs[kv.Value]);
                }
            }
        }

        private static void SpawnNearbyParticles(World world)
        {
            const float rangeSq = 28f * 28f;

            foreach (EntityPlayer player in world.Players.list)
            {
                if (player == null || player.IsDead()) continue;

                foreach (KeyValuePair<Vector3i, HazardType> kv in TrackedAir)
                {
                    Vector3 center = kv.Key.ToVector3() + new Vector3(0.5f, 0.5f, 0.5f);
                    if ((center - player.position).sqrMagnitude <= rangeSq)
                    {
                        GameManager.Instance.SpawnParticleEffectServer(
                            new ParticleEffect(HazardParticles[kv.Value], center, 1f, Color.white),
                            player.entityId);
                    }
                }
            }
        }
    }
}

