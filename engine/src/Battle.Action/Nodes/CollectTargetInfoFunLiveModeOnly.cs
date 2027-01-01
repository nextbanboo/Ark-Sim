using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CollectTargetInfoFunLiveModeOnly : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _collectRareTargetInfo;
        public string m_targetInfo;

        public override SourceType allowedSource
        {
            [Rva(0x1180c10)] get { return SourceType.ALL; }
        }
        [Rva(0x1180910)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1180910); }
        [Rva(0x1180b80)] public CollectTargetInfoFunLiveModeOnly() { throw new NoImpl(0x1180b80); }
    }
}
