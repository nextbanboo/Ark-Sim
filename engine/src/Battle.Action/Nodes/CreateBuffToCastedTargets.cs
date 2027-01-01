using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToCastedTargets : ActionNode, IBuffSource, ICreateBuffNode
    {
        public BuffData _buff;
        public ActionTargetType _buffSource;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x10f9780)] get { return SourceType.ALL; }
        }
        [Rva(0x10f9230)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f9230); }
        [Rva(0x10f9640)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10f9640); }
        [Rva(0x10f96d0)] public CreateBuffToCastedTargets() { throw new NoImpl(0x10f96d0); }
    }
}
