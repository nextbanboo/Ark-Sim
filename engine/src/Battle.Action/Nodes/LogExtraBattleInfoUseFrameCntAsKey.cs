using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoUseFrameCntAsKey : ActionNode
    {
        public ActionTargetType _target;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x10ee4d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ee0f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ee0f0); }
        [Rva(0x10ee460)] public LogExtraBattleInfoUseFrameCntAsKey() { throw new NoImpl(0x10ee460); }
    }
}
