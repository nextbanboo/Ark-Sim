using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerAbilityUseSelectorMergeBB : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _excludeTarget;
        public ActionTargetType _excludeTargetType;
        public bool _castDirectly;
        public bool _checkAbilityIsReady;
        public bool _checkSrcCastable;

        public override SourceType allowedSource
        {
            [Rva(0x1231770)] get { return SourceType.ALL; }
        }
        [Rva(0x1231080)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1231080); }
        [Rva(0x12316d0)] public TriggerAbilityUseSelectorMergeBB() { throw new NoImpl(0x12316d0); }
    }
}
