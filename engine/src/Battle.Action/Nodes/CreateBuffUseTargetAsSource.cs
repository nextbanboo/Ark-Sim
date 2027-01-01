using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffUseTargetAsSource : ActionNode, IBuffSource, ICreateBuffNode
    {
        public BuffData _buff;
        public ActionTargetType _buffOwner;
        public ActionTargetType _target;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x110aec0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110ab80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110ab80); }
        [Rva(0x110ad80)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x110ad80); }
        [Rva(0x110ae10)] public CreateBuffUseTargetAsSource() { throw new NoImpl(0x110ae10); }
    }
}
