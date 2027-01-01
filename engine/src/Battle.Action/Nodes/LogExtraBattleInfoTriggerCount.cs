using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoTriggerCount : ActionNode
    {
        public string _key;
        public int _additionValue;

        public override SourceType allowedSource
        {
            [Rva(0x10ede60)] get { return SourceType.ALL; }
        }
        [Rva(0x10edce0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10edce0); }
        [Rva(0x10eddf0)] public LogExtraBattleInfoTriggerCount() { throw new NoImpl(0x10eddf0); }
    }
}
