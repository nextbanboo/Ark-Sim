using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoKillCount : ActionNode
    {
        public string _key;
        public ActionTargetType _target;
        public int _additionValue;

        public override SourceType allowedSource
        {
            [Rva(0x10edc80)] get { return SourceType.ALL; }
        }
        [Rva(0x10eda20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10eda20); }
        [Rva(0x10edc10)] public LogExtraBattleInfoKillCount() { throw new NoImpl(0x10edc10); }
    }
}
