using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossTailSetSummonEnemyInterval : ActionNode
    {
        public ActionTargetType _targetType;
        public string _intervalKey;
        public float _interval;

        public override SourceType allowedSource
        {
            [Rva(0x10bbcb0)] get { return SourceType.ALL; }
        }
        [Rva(0x10bb9b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bb9b0); }
        [Rva(0x10bbc10)] public Act49sideBossTailSetSummonEnemyInterval() { throw new NoImpl(0x10bbc10); }
    }
}
