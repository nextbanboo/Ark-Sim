using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerAutoSkill : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _checkBeforeTrigger;
        public bool _useInputTarget;
        public ActionTargetType _inputTargetType;
        public bool _fallbackToProjectileSource;

        public override SourceType allowedSource
        {
            [Rva(0x11f0820)] get { return SourceType.ALL; }
        }
        [Rva(0x11f0530)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f0530); }
        [Rva(0x11f07b0)] public TriggerAutoSkill() { throw new NoImpl(0x11f07b0); }
    }
}
