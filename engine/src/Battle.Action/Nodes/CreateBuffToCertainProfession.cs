using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToCertainProfession : ActionNode, IBuffSource
    {
        public ProfessionCategory _professionMask;
        public BuffData _buffData;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x10fa050)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10f9c40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f9c40); }
        [Rva(0x10f9f50)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10f9f50); }
        [Rva(0x10f9ff0)] public CreateBuffToCertainProfession() { throw new NoImpl(0x10f9ff0); }
    }
}
