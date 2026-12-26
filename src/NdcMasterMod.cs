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
                SpawnParticlesForMap(player, TrackedAir, rangeSq);
                SpawnParticlesForMap(player, TrackedWater, rangeSq);
            }
        }

        private static void SpawnParticlesForMap(EntityPlayer player, Dictionary<Vector3i, HazardType> map, float rangeSq)
        {
            foreach (KeyValuePair<Vector3i, HazardType> kv in map)
            {
                Vector3 center = kv.Key.ToVector3() + new Vector3(0.5f, 0.5f, 0.5f);
                if ((center - player.position).sqrMagnitude  _changes)
        {
            if (HazardManager.IsSwapping) return;
            if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer) return;
            if (_changes == null) return;

            for (int i = 0; i < _changes.Count; i++)
            {
                BlockChangeInfo change = _changes[i];
                Block block = change.blockValue.Block;
                if (block == null) continue;
                string blockName = block.GetBlockName();
                if (string.IsNullOrEmpty(blockName)) continue;

                HazardManager.TryRegisterPlacedTrigger(change.pos, blockName);
            }
        }
    }
    [HarmonyPatch(typeof(ItemActionDynamic), nameof(ItemActionDynamic.ExecuteAction))]
    public static class Patch_ItemActionDynamic_ExecuteAction
    {
        public static void Postfix(ItemActionData _actionData, bool _bReleased)
        {
            if (!_bReleased) return;
            if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer) return;

            EntityPlayer player = _actionData?.invData?.holdingEntity as EntityPlayer;
            string heldName = _actionData?.invData?.item?.GetItemName();
            if (player == null || string.IsNullOrEmpty(heldName)) return;

            if (heldName == "airPurifier")
            {
                ItemValue charcoalVal = ItemClass.GetItem("resourceActivatedCharcoal");
                if (charcoalVal == null || charcoalVal.type == 0) return;

                int available = player.inventory.GetItemCount(charcoalVal) + player.bag.GetItemCount(charcoalVal);
                if (available <= 0) return;

                Vector3 targetCenter = player.position + player.GetLookVector() * 2.0f;
                int cleared = HazardManager.PurifyAirNear(targetCenter, available, 3.0f);
                if (cleared <= 0) return;

                int fromInv = Math.Min(cleared, player.inventory.GetItemCount(charcoalVal));
                if (fromInv > 0) player.inventory.DecItem(charcoalVal, fromInv);
                int remaining = cleared - fromInv;
                if (remaining > 0) player.bag.DecItem(charcoalVal, remaining);
                return;
            }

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
