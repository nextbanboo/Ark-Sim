using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetCharacterInfoToAbilityBlackboardAsKey : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _abilityName;
        public InfoType _infoType;
        public float _value;
        public bool _clearBeforeInsert;

        public override SourceType allowedSource
        {
            [Rva(0x1230790)] get { return SourceType.ALL; }
        }
        [Rva(0x1230390)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1230390); }
        [Rva(0x12306f0)] public SetCharacterInfoToAbilityBlackboardAsKey() { throw new NoImpl(0x12306f0); }

        public enum InfoType
        {
            ID = 0,
            UNIQUE_ID = 1,
        }
    }
}
