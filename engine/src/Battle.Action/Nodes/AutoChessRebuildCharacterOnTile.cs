using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessRebuildCharacterOnTile : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _target;
        public string _rangeId;
        public bool _createBuff;
        public BuffData _buff;
        public TargetOptions _targetOptions;

        public override SourceType allowedSource
        {
            [Rva(0x10d4ba0)] get { return SourceType.ALL; }
        }
        [Rva(0x10d38f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d38f0); }
        [Rva(0x10d4a80)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10d4a80); }
        [Rva(0x10d4b10)] public AutoChessRebuildCharacterOnTile() { throw new NoImpl(0x10d4b10); }
    }
}
