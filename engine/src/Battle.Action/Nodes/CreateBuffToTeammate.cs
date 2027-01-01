using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToTeammate : ActionNode, IBuffSource, ICreateBuffNode
    {
        public BuffData _buff;
        public ActionTargetType _buffSource;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x11813e0)] get { return SourceType.ALL; }
        }
        [Rva(0x1181050)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1181050); }
        [Rva(0x11812a0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11812a0); }
        [Rva(0x1181330)] public CreateBuffToTeammate() { throw new NoImpl(0x1181330); }
    }
}
