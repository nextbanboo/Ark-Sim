using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SaveHpToDynamicVar : ActionNode
    {
        public ActionTargetType _targetType;
        public SaveType _saveType;
        public string _buffNameOfBlackboard;
        public bool _alwaysAssign;

        public override SourceType allowedSource
        {
            [Rva(0x1265ad0)] get { return SourceType.ALL; }
        }
        [Rva(0x1265830)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            var target = GetActionTarget(ref snapshot, _targetType); if (target == null) return false;
            var buff = string.IsNullOrEmpty(_buffNameOfBlackboard) ? snapshot.buff : target.buffContainer.GetFirstBuffByKey(_buffNameOfBlackboard);
            if (buff == null && !string.IsNullOrEmpty(_buffNameOfBlackboard)) return false;
            var bb = buff.blackboard; if (!bb.TryGetFP("dynamic", out _) && !_alwaysAssign) return false;
            bb.Assign("dynamic", _saveType == SaveType.HP ? target.hp : _saveType == SaveType.LOST_HP ? target.maxHp - target.hp : (FP)0); return true;
        }
        [Rva(0x1265a60)] public SaveHpToDynamicVar() { throw new NoImpl(0x1265a60); }

        public enum SaveType
        {
            HP = 0,
            LOST_HP = 1,
        }
    }
}
