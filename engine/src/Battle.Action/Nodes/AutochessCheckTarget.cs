using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutochessCheckTarget : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _checkTargetIsBlackboardInstID;
        public bool _checkCardUidInBlackboard;

        public override SourceType allowedSource
        {
            [Rva(0x10d8280)] get { return SourceType.ALL; }
        }
        [Rva(0x10d7f60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d7f60); }
        [Rva(0x10d8210)] public AutochessCheckTarget() { throw new NoImpl(0x10d8210); }
    }
}
