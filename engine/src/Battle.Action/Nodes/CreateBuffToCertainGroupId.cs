using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToCertainGroupId : ActionNode, IBuffSource
    {
        public string _groupId;
        public BuffData _buffData;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x10f9be0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10f97e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f97e0); }
        [Rva(0x10f9ae0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10f9ae0); }
        [Rva(0x10f9b80)] public CreateBuffToCertainGroupId() { throw new NoImpl(0x10f9b80); }
    }
}
