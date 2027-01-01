using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAbilityBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _useSkillAbility;
        public string _blackboardKey;
        public string _defaultValue;
        public string _targetBlackboardKey;
        public bool stringValue;
        public bool _floatValue;

        public override SourceType allowedSource
        {
            [Rva(0x10dc510)] get { return SourceType.ALL; }
        }
        [Rva(0x10dc080)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10dc080); }
        [Rva(0x10dc420)] public AssignAbilityBlackboard() { throw new NoImpl(0x10dc420); }
    }
}
