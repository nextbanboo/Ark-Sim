using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoForCurrentPlayTime : ActionNode
    {
        public ActionTargetType _target;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x10ecc90)] get { return SourceType.ALL; }
        }
        [Rva(0x10ec9d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ec9d0); }
        [Rva(0x10ecc20)] public LogExtraBattleInfoForCurrentPlayTime() { throw new NoImpl(0x10ecc20); }
    }
}
