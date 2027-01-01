using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyCharacterAttackTriggerRangeId : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;
        public bool _useSpecifiedModeRangeId;
        public int _sourceMode;
        public int[] _modes;
        public bool _useCurrentModeRangeId;

        public override SourceType allowedSource
        {
            [Rva(0x1262b70)] get { return SourceType.ALL; }
        }
        [Rva(0x1262860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1262860); }
        [Rva(0x1262b10)] public ModifyCharacterAttackTriggerRangeId() { throw new NoImpl(0x1262b10); }
    }
}
