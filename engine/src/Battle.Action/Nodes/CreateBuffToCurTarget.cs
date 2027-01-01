using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToCurTarget : ActionNode, IBuffSource, ICreateBuffNode
    {
        public BuffData _buff;
        public ActionTargetType _buffSource;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x10faa80)] get { return SourceType.ALL; }
        }
        [Rva(0x10fa520)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10fa520); }
        [Rva(0x10fa940)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fa940); }
        [Rva(0x10fa9d0)] public CreateBuffToCurTarget() { throw new NoImpl(0x10fa9d0); }
    }
}
