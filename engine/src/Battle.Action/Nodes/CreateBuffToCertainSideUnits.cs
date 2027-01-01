using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToCertainSideUnits : ActionNode, IBuffSource, ICreateBuffNode
    {
        public SideType _sideMask;
        public BuffData _buff;
        public bool _isDerivedBuff;
        public bool _noSource;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x10fa4c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10fa0b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10fa0b0); }
        [Rva(0x10fa380)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fa380); }
        [Rva(0x10fa410)] public CreateBuffToCertainSideUnits() { throw new NoImpl(0x10fa410); }
    }
}
