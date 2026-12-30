using System;
using System.Collections;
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
        private static FieldInfo _maxOutputField;
        private static FieldInfo _stacksField;
        private static FieldInfo _isOnField;
        private static PropertyInfo _isOnProp;
        private static MethodInfo _refreshStatsMethod;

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
            _maxOutputField = genType.GetField("MaxOutput", flags);
            _stacksField = genType.GetField("Stacks", flags);
            _isOnField = genType.GetField("isOn", flags) ?? genType.GetField("IsOn", flags);
            _isOnProp = genType.GetProperty("IsOn", flags);
            _refreshStatsMethod = genType.GetMethod("RefreshPowerStats", flags, null, Type.EmptyTypes, null);
        }

        private static void SetNumericField(FieldInfo field, object target, int value)
        {
            if (field == null || target == null)
                return;

            Type ft = field.FieldType;
            int clamped = Math.Max(0, value);
            if (ft == typeof(ushort))
                field.SetValue(target, (ushort)Math.Min(ushort.MaxValue, clamped));
            else if (ft == typeof(short))
                field.SetValue(target, (short)Math.Min(short.MaxValue, clamped));
            else if (ft == typeof(int))
                field.SetValue(target, clamped);
            else if (ft == typeof(uint))
                field.SetValue(target, (uint)clamped);
            else if (ft == typeof(float))
                field.SetValue(target, (float)clamped);
        }

        private static PowerGenerator UnwrapGenerator(object entry)
        {
            if (entry is PowerGenerator direct)
                return direct;

            if (entry != null)
            {
                PropertyInfo valProp = entry.GetType().GetProperty("Value");
                if (valProp != null && valProp.GetValue(entry, null) is PowerGenerator dictVal)
                    return dictVal;
            }
            return null;
        }

        private static void EnsureEngineStacks(PowerGenerator gen)
        {
            if (_stacksField == null)
                return;

            if (!(_stacksField.GetValue(gen) is ItemStack[] stacks) || stacks.Length == 0)
                return;

            bool changed = false;
            for (int i = 0; i != stacks.Length; i++)
            {
                if (stacks[i] == null || stacks[i].IsEmpty())
                {
                    ItemValue engineVal = ItemClass.GetItem("smallEngine", false);
                    if (engineVal == null || engineVal.IsEmpty())
                        return;
                    engineVal.Quality = 6;
                    stacks[i] = new ItemStack(engineVal, 1);
                    changed = true;
                }
            }

            if (changed)
                _stacksField.SetValue(gen, stacks);
        }

        private static int ReadConfiguredMaxPower(Block block, PowerGenerator gen)
        {
            if (block != null && block.Properties != null && block.Properties.Values.TryGetValue("MaxPower", out string raw))
            {
                if (int.TryParse(raw, out int parsed) && parsed > 0)
                    return parsed;
            }

            if (_maxPowerField != null)
            {
                object val = _maxPowerField.GetValue(gen);
                if (val != null)
                {
                    int existing = Convert.ToInt32(val);
                    if (existing > 0)
                        return existing;
                }
            }

            return 2000;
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
            if (!(rawList is IEnumerable sources))
                return;

            foreach (object entry in sources)
            {
                PowerGenerator gen = UnwrapGenerator(entry);
                if (gen == null)
                    continue;

                Block block = gen.BlockID > 0 && gen.BlockID < Block.list.Length ? Block.list[gen.BlockID] : null;
                string blockName = block?.GetBlockName();
                if (string.IsNullOrEmpty(blockName) || !blockName.StartsWith("ndcGen", StringComparison.Ordinal))
                    continue;

                int targetWatts = ReadConfiguredMaxPower(block, gen);
                EnsureEngineStacks(gen);

                if (_refreshStatsMethod != null)
                    _refreshStatsMethod.Invoke(gen, null);

                if (_maxFuelField != null && _currentFuelField != null)
                {
                    object maxFuel = _maxFuelField.GetValue(gen);
                    if (maxFuel != null)
                        _currentFuelField.SetValue(gen, maxFuel);
                }

                SetNumericField(_maxPowerField, gen, targetWatts);
                SetNumericField(_maxOutputField, gen, targetWatts);
                SetNumericField(_currentPowerField, gen, targetWatts);

                if (_isOnProp != null && _isOnProp.CanWrite)
                    _isOnProp.SetValue(gen, true, null);
                else if (_isOnField != null)
                    _isOnField.SetValue(gen, true);
            }
        }
    }
}
