using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyCursorTargetPos : ActionNode
    {
        public ActionTargetType _target;
        public int _cursorIndexOffset;
        public string _rowKey;
        public string _colKey;

        public override SourceType allowedSource
        {
            [Rva(0x120e500)] get { return SourceType.ALL; }
        }
        [Rva(0x120e270)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120e270); }
        [Rva(0x120e450)] public CheckEnemyCursorTargetPos() { throw new NoImpl(0x120e450); }
    }
}
