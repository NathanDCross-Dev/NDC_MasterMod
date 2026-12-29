using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace NDC_MasterMod
{
    public class NdcPowerAndLightsModApi : IModApi
    {
        public void InitMod(Mod _modInstance)
        {
            ModEvents.GameUpdate.RegisterHandler(OnGameUpdate);
            Debug.Log("[NDC_MasterMod] Registered NdcPowerAndLightsModApi.");
        }

        private static void OnGameUpdate(ref ModEvents.SGameUpdateData _data)
        {
            PowerAndLightsManager.Update(Time.deltaTime);
        }
    }

    public static class PowerAndLightsManager
    {
        private static float _powerTimer;
        private static bool _powerReflectionReady;
        private static FieldInfo _powerDictField;
        private static PropertyInfo _powerDictProp;
        private static FieldInfo _maxFuelField;
        private static FieldInfo _currentFuelField;
        private static FieldInfo _maxPowerField;
        private static FieldInfo _currentPowerField;
        private static FieldInfo _isOnField;
        private static PropertyInfo _isOnProp;

        public static void Update(float dt)
        {
            World world = GameManager.Instance?.World;
            if (world == null)
                return;
            _powerTimer += dt;
            if (_powerTimer >= 0.5f)
            {
                _powerTimer = 0f;
                MaintainNdcGenerators();
            }
        }
        private static void EnsurePowerReflection(Type genType)
        {
            if (_powerReflectionReady)
                return;
            _powerReflectionReady = true;

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            Type pmType = typeof(PowerManager);
            _powerDictField = pmType.GetField("PowerSources", flags) ?? pmType.GetField("powerSources", flags);
            _powerDictProp = pmType.GetProperty("PowerSources", flags) ?? pmType.GetProperty("powerSources", flags);

            _maxFuelField = genType.GetField("MaxFuel", flags);
            _currentFuelField = genType.GetField("CurrentFuel", flags);
            _maxPowerField = genType.GetField("MaxPower", flags);
            _currentPowerField = genType.GetField("CurrentPower", flags);
            _isOnField = genType.GetField("isOn", flags) ?? genType.GetField("IsOn", flags);
            _isOnProp = genType.GetProperty("IsOn", flags);
        }

        private static void MaintainNdcGenerators()
        {
            ConnectionManager conn = SingletonMonoBehaviour<ConnectionManager>.Instance;
            if (conn == null || !conn.IsServer)
                return;

            PowerManager pm = PowerManager.Instance;
            if (pm == null)
                return;

            EnsurePowerReflection(typeof(PowerGenerator));

            object rawList = _powerDictField != null ? _powerDictField.GetValue(pm) : _powerDictProp?.GetValue(pm, null);
            if (!(rawList is System.Collections.IEnumerable sources))
                return;

            foreach (object entry in sources)
            {
                if (!(entry is PowerGenerator gen))
                    continue;

                string blockName = gen.BlockID > 0 ? Block.list[gen.BlockID]?.GetBlockName() : null;
                if (string.IsNullOrEmpty(blockName) || !blockName.StartsWith("ndcGen"))
                    continue;

                if (_maxFuelField != null && _currentFuelField != null)
                    _currentFuelField.SetValue(gen, _maxFuelField.GetValue(gen));

                if (_maxPowerField != null && _currentPowerField != null)
                    _currentPowerField.SetValue(gen, _maxPowerField.GetValue(gen));

                if (_isOnProp != null && _isOnProp.CanWrite)
                    _isOnProp.SetValue(gen, true, null);
                else if (_isOnField != null)
                    _isOnField.SetValue(gen, true);
            }
        }
    }
}