using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoInstId : ActionNode
    {
        public ActionTargetType _target;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x10ed9c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ed6f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ed6f0); }
        [Rva(0x10ed950)] public LogExtraBattleInfoInstId() { throw new NoImpl(0x10ed950); }
    }
}
