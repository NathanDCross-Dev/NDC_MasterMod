using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace NDC_MasterMod
{
    public class NdcTileEntityGuardModApi : IModApi
    {
        public void InitMod(Mod _modInstance)
        {
            try
            {
                new Harmony("com.ndc.mastermod.tileentityguard").PatchAll(Assembly.GetExecutingAssembly());
                Debug.Log("[NDC_MasterMod] Registered NdcTileEntityGuardModApi.");
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NDC_MasterMod] TileEntityGuard patch warning: " + ex.Message);
            }
        }
    }

    [HarmonyPatch(typeof(TileEntityComposite), "OnLoad")]
    public static class Patch_TileEntityComposite_OnLoad_Guard
    {
        public static Exception Finalizer(Exception __exception)
        {
            return __exception is NullReferenceException ? null : __exception;
        }
    }

    [HarmonyPatch(typeof(TileEntityComposite), "OnUnload")]
    public static class Patch_TileEntityComposite_OnUnload_Guard
    {
        public static Exception Finalizer(Exception __exception)
        {
            return __exception is NullReferenceException ? null : __exception;
        }
    }

    [HarmonyPatch(typeof(TileEntityComposite), "write")]
    public static class Patch_TileEntityComposite_Write_Guard
    {
        public static Exception Finalizer(Exception __exception)
        {
            return __exception is NullReferenceException ? null : __exception;
        }
    }
}