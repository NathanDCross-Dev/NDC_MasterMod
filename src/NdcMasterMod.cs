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
            ModEvents.GameUpdate.RegisterHandler((ref ModEvents.SGameUpdateData _data) => HazardManager.OnGameUpdate());
            ModEvents.GameStartDone.RegisterHandler((ref ModEvents.SGameStartDoneData _data) => HazardManager.LoadState());
            ModEvents.GameShutdown.RegisterHandler((ref ModEvents.SGameShutdownData _data) => HazardManager.SaveState());
            Debug.Log("[NDC_MasterMod] Registered ModEvents handlers.");
            try
            {
                var harmony = new Harmony("com.ndc.mastermod");
                harmony.PatchAll();
                Debug.Log("[NDC_MasterMod] Harmony patches applied.");
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] Harmony PatchAll warning (tick scanner still active): " + ex.Message);
            }
        }
    }
    public static class HazardManager
    {
        public static readonly Dictionary< Vector3i, HazardType > TrackedWater = new Dictionary< Vector3i, HazardType >();
        public static readonly Dictionary< Vector3i, HazardType > TrackedAir = new Dictionary< Vector3i, HazardType >();
        private static readonly Dictionary< string, HazardType > WaterTriggerBlocks = new Dictionary< string, HazardType >
        {
            { "ndcWaterWhitePhosphorus", HazardType.Fire },
            { "ndcWaterDiseaseRiddled", HazardType.Infection },
            { "ndcWaterFreezing", HazardType.Cold },
            { "ndcWaterRadioactive", HazardType.Radiation },
            { "ndcWaterIndustrialRunoff", HazardType.Acid },
            { "ndcWaterBoiling", HazardType.Heated }
        };
        private static readonly Dictionary< string, HazardType > AirTriggerBlocks = new Dictionary< string, HazardType >
        {
            { "ndcAirPyrophoricVapor", HazardType.Fire },
            { "ndcAirBioaerosolCloud", HazardType.Infection },
            { "ndcAirLiquidNitrogenVapor", HazardType.Cold },
            { "ndcAirRadonGas", HazardType.Radiation },
            { "ndcAirSulfuricGas", HazardType.Acid },
            { "ndcAirCarbonDioxide", HazardType.Suffocation },
            { "ndcAirSuperheatedSteam", HazardType.Heated }
        };
        public static readonly Dictionary< HazardType, string > HazardBuffs = new Dictionary< HazardType, string >
        {
            { HazardType.Fire, "buffBurningEnvironment" },
            { HazardType.Infection, "buffNdcBioInfection" },
            { HazardType.Cold, "buffElementFreezing" },
            { HazardType.Radiation, "buffRadiation03" },
            { HazardType.Acid, "buffNdcAcidBurn" },
            { HazardType.Suffocation, "buffNdcSuffocation" },
            { HazardType.Heated, "buffNdcDesertHeat" }
        };
        public static readonly Dictionary< HazardType, string > HazardParticles = new Dictionary< HazardType, string >
        {
            { HazardType.Fire, "ember_pile" },
            { HazardType.Infection, "smoke" },
            { HazardType.Cold, "smoke" },
            { HazardType.Radiation, "smoke" },
            { HazardType.Acid, "smoke" },
            { HazardType.Suffocation, "smoke" },
            { HazardType.Heated, "hotembers" }
        };
        public static readonly Dictionary< string, HazardType > FilledLeadBuckets = new Dictionary< string, HazardType >
        {
            { "itemNdcLeadBucketWhitePhosphorus", HazardType.Fire },
            { "itemNdcLeadBucketDiseaseRiddled", HazardType.Infection },
            { "itemNdcLeadBucketFreezing", HazardType.Cold },
            { "itemNdcLeadBucketRadioactive", HazardType.Radiation },
            { "itemNdcLeadBucketIndustrialRunoff", HazardType.Acid },
            { "itemNdcLeadBucketBoiling", HazardType.Heated }
        };
        public static readonly Dictionary< HazardType, string > BucketByHazard = new Dictionary< HazardType, string >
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
        internal static bool IsSwapping;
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
            List< string > lines = new List< string >(TrackedWater.Count + TrackedAir.Count);
            foreach (KeyValuePair< Vector3i, HazardType > kv in TrackedWater)
                lines.Add($"W,{kv.Key.x},{kv.Key.y},{kv.Key.z},{kv.Value}");
            foreach (KeyValuePair< Vector3i, HazardType > kv in TrackedAir)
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

        public static void SyncWaterVoxelToClients(Vector3i pos, WaterValue waterVal)
        {
            ConnectionManager conn = SingletonMonoBehaviour< ConnectionManager >.Instance;
            if (conn == null || !conn.IsServer) return;

            try
            {
                NetPackageWaterSet pkg = NetPackageManager.GetPackage< NetPackageWaterSet >();
                if (pkg == null) return;

                foreach (System.Reflection.MethodInfo m in typeof(NetPackageWaterSet).GetMethods(
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance))
                {
                    if (m.Name != "Setup") continue;
                    System.Reflection.ParameterInfo[] ps = m.GetParameters();
                    object[] args = new object[ps.Length];
                    bool matched = true;

                    for (int i = 0; i < ps.Length; i++)
                    {
                        Type pt = ps[i].ParameterType;
                        if (pt == typeof(Vector3i)) args[i] = pos;
                        else if (pt == typeof(WaterValue)) args[i] = waterVal;
                        else if (pt == typeof(int)) args[i] = 0;
                        else if (pt == typeof(bool)) args[i] = false;
                        else { matched = false; break; }
                    }

                    if (matched)
                    {
                        m.Invoke(pkg, args);
                        conn.SendPackage(pkg);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] SyncWaterVoxelToClients warning: " + ex.Message);
            }
        }

        public static void ReplaceWithAirAndWater(Vector3i pos, bool fillWater)
        {
            World world = GameManager.Instance?.World;
            if (world == null) return;

            IsSwapping = true;
            try
            {
                List< BlockChangeInfo > changes = new List< BlockChangeInfo >
                {
                    new BlockChangeInfo(pos, BlockValue.Air, false, true)
                };
                world.SetBlocksRPC(changes);

                if (fillWater && world.GetChunkFromWorldPos(pos) is Chunk chunk)
                {
                    chunk.SetWater(World.toBlockXZ(pos.x), pos.y, World.toBlockXZ(pos.z), WaterValue.Full);
                    SyncWaterVoxelToClients(pos, WaterValue.Full);
                }
            }
            finally
            {
                IsSwapping = false;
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
                SyncWaterVoxelToClients(pos, WaterValue.Empty);
            }
            TrackedWater.Remove(pos);
            return true;
        }

        public static bool ConsumeSingleItem(EntityPlayer player, ItemValue itemVal)
        {
            if (player == null || itemVal == null || itemVal.type == 0) return false;
            if (player.inventory.GetItemCount(itemVal) > 0)
            {
                player.inventory.DecItem(itemVal, 1);
                return true;
            }
            if (player.bag.GetItemCount(itemVal) > 0)
            {
                player.bag.DecItem(itemVal, 1);
                return true;
            }
            return false;
        }

        public static int PurifyAirNear(Vector3 center, float halfExtent = 5.0f)
        {
            List< Vector3i > toRemove = new List< Vector3i >();

            foreach (KeyValuePair< Vector3i, HazardType > kv in TrackedAir)
            {
                Vector3 cellCenter = kv.Key.ToVector3() + new Vector3(0.5f, 0.5f, 0.5f);
                if (Math.Abs(cellCenter.x - center.x) > halfExtent) continue;
                if (Math.Abs(cellCenter.y - center.y) > halfExtent) continue;
                if (Math.Abs(cellCenter.z - center.z) > halfExtent) continue;
                toRemove.Add(kv.Key);
            }

            foreach (Vector3i pos in toRemove)
                TrackedAir.Remove(pos);

            return toRemove.Count;
        }

        public static void TryRunHeldAirPurifier(EntityPlayer player)
        {
            if (player == null || !player.IsCrouching) return;
            string heldName = player.inventory?.holdingItem?.GetItemName();
            if (heldName != "airPurifier") return;

            ItemValue charcoalVal = ItemClass.GetItem("resourceActivatedCharcoal");
            if (charcoalVal == null || charcoalVal.type == 0) return;

            int available = player.inventory.GetItemCount(charcoalVal) + player.bag.GetItemCount(charcoalVal);
            if (available <= 0) return;

            int cleared = PurifyAirNear(player.position, 5.0f);
            if (cleared == 0) return;

            if (!ConsumeSingleItem(player, charcoalVal)) return;

            foreach (string buffName in HazardBuffs.Values)
                player.Buffs.RemoveBuff(buffName);

            SaveState();
        }
        public static void TryRunHeldChemicalShower(EntityPlayer player, World world)
        {
            if (player == null || world == null || !player.IsCrouching) return;
            string heldName = player.inventory?.holdingItem?.GetItemName();
            if (heldName != "itemAntibioticScrub") return;

            ItemValue scrubVal = ItemClass.GetItem("itemAntibioticScrub");
            if (scrubVal == null || scrubVal.type == 0) return;

            Vector3 pPos = player.position;
            Vector3i origin = new Vector3i(pPos);

            for (int dx = -3; dx <= 3; dx++)
            {
                for (int dy = 0; dy <= 3; dy++)
                {
                    for (int dz = -3; dz <= 3; dz++)
                    {
                        Vector3i bPos = new Vector3i(origin.x + dx, origin.y + dy, origin.z + dz);
                        BlockValue bv = world.GetBlock(bPos);
                        Block block = bv.Block;
                        if (block == null) continue;

                        string blockName = block.GetBlockName();
                        if (blockName != "ndcChemicalShowerOff" && blockName != "ndcChemicalShower")
                            continue;

                        Vector3 showerCenter = new Vector3(bPos.x + 0.5f, bPos.y + 0.5f, bPos.z + 0.5f);
                        Vector3 toPlayer = pPos - showerCenter;

                        float horizDist = Mathf.Sqrt(toPlayer.x * toPlayer.x + toPlayer.z * toPlayer.z);
                        if (horizDist > 2.5f || toPlayer.y > 0.5f || toPlayer.y < -2.2f)
                            continue;

                        Quaternion rot = block.shape.GetRotation(bv);
                        Vector3 forward = rot * Vector3.forward;
                        forward.y = 0f;
                        if (forward.sqrMagnitude > 0.001f)
                        {
                            forward.Normalize();
                            Vector3 flatToPlayer = new Vector3(toPlayer.x, 0f, toPlayer.z);
                            if (flatToPlayer.sqrMagnitude > 0.04f && Vector3.Dot(forward, flatToPlayer.normalized) < 0.25f)
                                continue;
                        }

                        if (!ConsumeSingleItem(player, scrubVal)) return;

                        player.Buffs.AddBuff("buffNdcChemShowerCleanse");
                        player.Buffs.SetCustomVar("$wetness", 0.5f);
                        player.Buffs.AddBuff("buffElementWet");
                        return;
                    }
                }
            }
        }

        public static void OnGameUpdate()
        {
            if (!SingletonMonoBehaviour< ConnectionManager >.Instance.IsServer) return;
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
            List< Vector3i > dried = new List< Vector3i >();
            List< KeyValuePair< Vector3i, HazardType > > additions = new List< KeyValuePair< Vector3i, HazardType > >();

            foreach (KeyValuePair< Vector3i, HazardType > kv in TrackedWater)
            {
                if (!(world.GetChunkFromWorldPos(kv.Key) is Chunk chunk))
                {
                    dried.Add(kv.Key);
                    continue;
                }

                int mass = chunk.GetWater(World.toBlockXZ(kv.Key.x), kv.Key.y, World.toBlockXZ(kv.Key.z)).GetMass();
                if (mass == 0)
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
                            additions.Add(new KeyValuePair< Vector3i, HazardType >(nPos, kv.Value));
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

        private static void ScanNearbyPlacedTriggers(World world, Vector3 playerPos)
        {
            Vector3i origin = new Vector3i(playerPos);
            for (int dx = -4; dx <= 4; dx++)
            {
                for (int dy = -2; dy <= 3; dy++)
                {
                    for (int dz = -4; dz <= 4; dz++)
                    {
                        Vector3i pos = new Vector3i(origin.x + dx, origin.y + dy, origin.z + dz);
                        BlockValue bv = world.GetBlock(pos);
                        Block block = bv.Block;
                        if (block == null) continue;
                        string blockName = block.GetBlockName();
                        if (!string.IsNullOrEmpty(blockName))
                            TryRegisterPlacedTrigger(pos, blockName);
                    }
                }
            }
        }

        private static void TickPlayerHazards(World world)
        {
            const float airRadiusSq = 2.5f * 2.5f;

            foreach (EntityPlayer player in world.Players.list)
            {
                if (player == null || player.IsDead()) continue;
                TryRunHeldAirPurifier(player);
                TryRunHeldChemicalShower(player, world);

                Vector3 pPos = player.position;
                ScanNearbyPlacedTriggers(world, pPos);

                Vector3i feetBlock = new Vector3i(pPos);
                if (TrackedWater.TryGetValue(feetBlock, out HazardType wHazard))
                    player.Buffs.AddBuff(HazardBuffs[wHazard]);

                foreach (KeyValuePair< Vector3i, HazardType > kv in TrackedAir)
                {
                    Vector3 cellCenter = kv.Key.ToVector3() + new Vector3(0.5f, 0.5f, 0.5f);
                    float distSq = (cellCenter - pPos).sqrMagnitude;
                    if (distSq > airRadiusSq) continue;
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
                SpawnParticlesForMap(player, TrackedAir, rangeSq);
                SpawnParticlesForMap(player, TrackedWater, rangeSq);
            }
        }

        private static void SpawnParticlesForMap(
            EntityPlayer player,
            Dictionary< Vector3i, HazardType > map,
            float rangeSq)
        {
            foreach (KeyValuePair< Vector3i, HazardType > kv in map)
            {
                Vector3 center = kv.Key.ToVector3() + new Vector3(0.5f, 0.5f, 0.5f);
                float distSq = (center - player.position).sqrMagnitude;
                if (distSq > rangeSq) continue;

                ParticleType particleType = (ParticleType)ParticleEffect.ToId(HazardParticles[kv.Value]);
                GameManager.Instance.SpawnParticleEffectServer(
                    new ParticleEffect(particleType, center, 1f, Color.white),
                    player.entityId);
            }
        }
    }
    [HarmonyPatch(typeof(GameManager), nameof(GameManager.SetBlocksRPC))]
    public static class Patch_GameManager_SetBlocksRPC
    {
        private static readonly System.Reflection.FieldInfo PosField = ResolvePosField();

        private static System.Reflection.FieldInfo ResolvePosField()
        {
            Type t = typeof(BlockChangeInfo);
            var exact = t.GetField("pos");
            if (exact != null && exact.FieldType == typeof(Vector3i)) return exact;

            foreach (var f in t.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance))
            {
                if (f.FieldType == typeof(Vector3i)) return f;
            }
            return null;
        }

        public static void Postfix(List< BlockChangeInfo > _changes)
        {
            if (HazardManager.IsSwapping) return;
            if (!SingletonMonoBehaviour< ConnectionManager >.Instance.IsServer) return;
            if (_changes == null || PosField == null) return;

            for (int i = 0; i < _changes.Count; i++)
            {
                BlockChangeInfo change = _changes[i];
                Block block = change.blockValue.Block;
                if (block == null) continue;
                string blockName = block.GetBlockName();
                if (string.IsNullOrEmpty(blockName)) continue;

                Vector3i cellPos = (Vector3i)PosField.GetValue(change);
                HazardManager.TryRegisterPlacedTrigger(cellPos, blockName);
            }
        }
    }

    [HarmonyPatch(typeof(ItemActionDynamic), nameof(ItemActionDynamic.ExecuteAction))]
    public static class Patch_ItemActionDynamic_ExecuteAction
    {
        public static void Postfix(ItemActionData _actionData, bool _bReleased)
        {
            if (!SingletonMonoBehaviour< ConnectionManager >.Instance.IsServer) return;

            EntityPlayer player = _actionData?.invData?.holdingEntity as EntityPlayer;
            string heldName = _actionData?.invData?.item?.GetItemName();
            if (player == null || string.IsNullOrEmpty(heldName)) return;

            if (heldName == "airPurifier")
            {
                ItemValue charcoalVal = ItemClass.GetItem("resourceActivatedCharcoal");
                if (charcoalVal == null || charcoalVal.type == 0) return;

                int available = player.inventory.GetItemCount(charcoalVal) + player.bag.GetItemCount(charcoalVal);
                if (available <= 0) return;

                int cleared = HazardManager.PurifyAirNear(player.position, 10.0f);
                if (cleared == 0) return;

                if (!HazardManager.ConsumeSingleItem(player, charcoalVal)) return;

                foreach (string buffName in HazardManager.HazardBuffs.Values)
                    player.Buffs.RemoveBuff(buffName);

                HazardManager.SaveState();
                return;
            }

            if (!_bReleased) return;

            if (heldName == "itemNdcLeadBucket")
            {
                Vector3 lookTarget = player.position + player.GetLookVector() * 2.5f;
                Vector3i targetPos = new Vector3i(lookTarget);
                if (HazardManager.TryScoopWithLeadBucket(targetPos, out string filledName))
                {
                    ItemValue emptyVal = ItemClass.GetItem("itemNdcLeadBucket");
                    ItemValue filledVal = ItemClass.GetItem(filledName);
                    if (emptyVal != null && filledVal != null && filledVal.type != 0)
                    {
                        player.inventory.DecItem(emptyVal, 1);
                        ItemStack stack = new ItemStack(filledVal, 1);
                        if (!player.inventory.AddItem(stack))
                            player.bag.AddItem(stack);
                    }
                }
                return;
            }

            if (HazardManager.FilledLeadBuckets.TryGetValue(heldName, out HazardType pourHazard))
            {
                Vector3 lookTarget = player.position + player.GetLookVector() * 2.5f;
                Vector3i pourPos = new Vector3i(lookTarget);
                HazardManager.TrackedWater[pourPos] = pourHazard;
                HazardManager.ReplaceWithAirAndWater(pourPos, true);

                ItemValue filledVal = ItemClass.GetItem(heldName);
                ItemValue emptyVal = ItemClass.GetItem("itemNdcLeadBucket");
                if (filledVal != null && emptyVal != null && emptyVal.type != 0)
                {
                    player.inventory.DecItem(filledVal, 1);
                    ItemStack emptyStack = new ItemStack(emptyVal, 1);
                    if (!player.inventory.AddItem(emptyStack))
                        player.bag.AddItem(emptyStack);
                }
            }
        }
    }
}
