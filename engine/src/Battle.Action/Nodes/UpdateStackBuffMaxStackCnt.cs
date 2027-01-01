using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateStackBuffMaxStackCnt : ActionNode
    {
        public ActionTargetType _buffOwner;
        public string _maxStackCntKey;
        public int _defaultMaxStackCnt;

        public override SourceType allowedSource
        {
            [Rva(0x1105290)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1105090)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1105090); }
        [Rva(0x11051f0)] public UpdateStackBuffMaxStackCnt() { throw new NoImpl(0x11051f0); }
    }
}
