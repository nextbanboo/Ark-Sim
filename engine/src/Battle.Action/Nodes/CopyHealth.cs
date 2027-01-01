using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CopyHealth : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _copyByRatio;
        public bool _skipModifierEvent;

        public override SourceType allowedSource
        {
            [Rva(0x1159f50)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1159b60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1159b60); }
        [Rva(0x1159ee0)] public CopyHealth() { throw new NoImpl(0x1159ee0); }
    }
}
