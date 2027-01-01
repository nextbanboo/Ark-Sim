using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToFootball : ActionNode, IBuffSource
    {
        public ActionTargetType _targetType;
        public BuffData _buffData;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x1180ff0)] get { return SourceType.ALL; }
        }
        [Rva(0x1180c70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1180c70); }
        [Rva(0x1180ee0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1180ee0); }
        [Rva(0x1180f80)] public CreateBuffToFootball() { throw new NoImpl(0x1180f80); }
    }
}
