using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoForTotalEnemyCnt : ActionNode
    {
        public ActionTargetType _target;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x10ed690)] get { return SourceType.ALL; }
        }
        [Rva(0x10ed410)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ed410); }
        [Rva(0x10ed620)] public LogExtraBattleInfoForTotalEnemyCnt() { throw new NoImpl(0x10ed620); }
    }
}
