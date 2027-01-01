using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToBindingTiles : ActionNode, IBuffSource
    {
        public BuffData _buff;
        public ActionTargetType _source;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;
        public bool _excludeRootTile;

        public override SourceType allowedSource
        {
            [Rva(0x10f8450)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10f7f50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f7f50); }
        [Rva(0x10f8350)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10f8350); }
        [Rva(0x10f83e0)] public CreateBuffToBindingTiles() { throw new NoImpl(0x10f83e0); }
    }
}
