using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RebuildCharacterOnRandomTile : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _target;
        public bool _createBuff;
        public BuffData _buff;

        public override SourceType allowedSource
        {
            [Rva(0x1264330)] get { return SourceType.ALL; }
        }
        [Rva(0x1263bc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1263bc0); }
        [Rva(0x1264240)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1264240); }
        [Rva(0x12642d0)] public RebuildCharacterOnRandomTile() { throw new NoImpl(0x12642d0); }
    }
}
