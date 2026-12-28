using System;
using System.Collections.Generic;
using UnityEngine;

namespace NDC_MasterMod
{
    public class NdcCityWallRepairModApi : IModApi
    {
        public void InitMod(Mod _modInstance)
        {
            ModEvents.PlayerSpawnedInWorld.RegisterHandler(OnPlayerSpawned);
        }

        private static void OnPlayerSpawned(ref ModEvents.SPlayerSpawnedInWorldData _data)
        {
            World world = GameManager.Instance?.World;
            if (world == null)
                return;

            try
            {
                EntityPlayer joined = world.GetEntity(_data.EntityId) as EntityPlayer;
                ClientInfo cInfo = _data.ClientInfo;
                if (joined != null && cInfo != null)
                {
                    bool isAdmin = GameManager.Instance.adminTools != null
                        && GameManager.Instance.adminTools.Users.GetUserPermissionLevel(cInfo) == 0;
                    if (isAdmin)
                        joined.Buffs.AddBuff("buffNdcServerAdmin");
                    else
                        joined.Buffs.RemoveBuff("buffNdcServerAdmin");
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] Admin buff check warning: " + ex.Message);
            }

            try
            {
                List<BlockChangeInfo> repairs = new List<BlockChangeInfo>();
                foreach (Chunk chunk in world.ChunkCache.GetChunkArrayCopySync())
                {
                    if (chunk == null)
                        continue;

                    Vector3i worldOrigin = chunk.GetWorldPos();
                    for (int x = 0; x < 16; x++)
                    {
                        for (int z = 0; z < 16; z++)
                        {
                            for (int y = 0; y < 256; y++)
                            {
                                BlockValue bv = chunk.GetBlock(x, y, z);
                                if (bv.damage <= 0 || bv.isair)
                                    continue;

                                string blockName = bv.Block?.GetBlockName();
                                if (blockName != null && (blockName.StartsWith("ndcCityFrame")
                                    || blockName.StartsWith("ndcCityWood")
                                    || blockName.StartsWith("ndcCityCobblestone")))
                                {
                                    bv.damage = 0;
                                    repairs.Add(new BlockChangeInfo(worldOrigin + new Vector3i(x, y, z), bv, false));
                                }
                            }
                        }
                    }
                }

                if (repairs.Count > 0)
                    GameManager.Instance.SetBlocksRPC(repairs, null);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] City wall login repair warning: " + ex.Message);
            }
        }
    }
}
