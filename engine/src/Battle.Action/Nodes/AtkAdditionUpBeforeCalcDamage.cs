using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AtkAdditionUpBeforeCalcDamage : ActionNode
    {
        public bool _filterDamageType;
        public DamageType _damageType;
        public float _defaultValue;
        public string _atkAdditionKey;

        public override SourceType allowedSource
        {
            [Rva(0x116d220)] get { return SourceType.ALL; }
        }
        [Rva(0x116d050)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if (string.IsNullOrEmpty(_atkAdditionKey) || _filterDamageType && snapshot.atkInfo.damageType != _damageType) return false; snapshot.atkInfo.atkAddition = snapshot.atkInfo.atkAddition + blackboard.GetFpOrDefault(_atkAdditionKey, (FP)_defaultValue, true); return true; }
        [Rva(0x116d190)] public AtkAdditionUpBeforeCalcDamage() { throw new NoImpl(0x116d190); }
    }
}
