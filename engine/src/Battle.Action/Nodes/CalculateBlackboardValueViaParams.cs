using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CalculateBlackboardValueViaParams : ActionNode
    {
        public string _inputKey;
        public string _outputKey;
        public string _multiplyParamKey;
        public string _dividedParamKey;
        public bool _useRemainder;
        public string _addParamKey;
        public string _minusParamKey;
        public string _minValueKey;
        public string _maxValueKey;
        public bool _finalAbs;
        public bool _finalCeil;
        public bool _finalFloor;
        public bool _finalRound;
        public bool _useAbilityBlackboard;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x10ea5f0)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10ea650)] get { throw new NoImpl(0x10ea650); }
        }
        [Rva(0x10ea0d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            if (_useAbilityBlackboard)
            {
                if (string.IsNullOrEmpty(_abilityName)) return false;
                if (!GetActionTarget(ref snapshot, ActionTargetType.BUFF_OWNER).TryFindFirstAttachedAbility(_abilityName, out var ability, false)) return false;
                if (ability == null) return false;
                blackboard = ability.blackboard;
            }
            if (!blackboard.ContainsKey(_inputKey) || string.IsNullOrEmpty(_outputKey)) return false;
            float input = blackboard.GetFloatOrDefault(_inputKey, 0f, false);
            float mul = blackboard.GetFloatOrDefault(_multiplyParamKey, 1f, false);
            float div = blackboard.GetFloatOrDefault(_dividedParamKey, 1f, false);
            float add = blackboard.GetFloatOrDefault(_addParamKey, 0f, false);
            float sub = blackboard.GetFloatOrDefault(_minusParamKey, 0f, false);
            if (div > 0f)
            {
                float result = _useRemainder ? (mul * input) % div : (mul * input) / div;
                if (add != 0f) result += add;
                if (sub != 0f) result -= sub;
                if (_finalAbs) result = MathF.Abs(result);
                if (_finalCeil) result = (float)(int)Math.Ceiling(result);
                if (_finalFloor) result = (float)(int)Math.Floor(result);
                if (_finalRound) result = (float)(int)Math.Round((double)result, MidpointRounding.ToEven);
                if (!string.IsNullOrEmpty(_minValueKey))
                {
                    float min = blackboard.GetFloatOrDefault(_minValueKey, 0f, false);
                    if (result <= min) result = min;
                }
                if (!string.IsNullOrEmpty(_maxValueKey))
                {
                    float max = blackboard.GetFloatOrDefault(_maxValueKey, 0f, false);
                    if (max <= result) result = max;
                }
                blackboard.Assign(_outputKey, result);
            }
            return true;
        }
        [Rva(0x10ea560)] public CalculateBlackboardValueViaParams() { throw new NoImpl(0x10ea560); }
    }
}
