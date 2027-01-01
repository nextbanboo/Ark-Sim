using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetCastSkillManualTriggerOnly : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _value;

        public override SourceType allowedSource
        {
            [Rva(0x11e4700)] get { return SourceType.ALL; }
        }
        [Rva(0x11e4490)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e4490); }
        [Rva(0x11e4690)] public SetCastSkillManualTriggerOnly() { throw new NoImpl(0x11e4690); }
    }
}
