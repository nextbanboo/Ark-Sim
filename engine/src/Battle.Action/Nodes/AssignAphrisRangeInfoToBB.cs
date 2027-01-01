using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAphrisRangeInfoToBB : ActionNode
    {
        public ActionTargetType _aphrisRangeSource;
        public ActionTargetType _target;
        public string _gridIndexBbKey;
        public string _dirChangeTimesBbKey;
        public string _extendTimesBbKey;

        public override SourceType allowedSource
        {
            [Rva(0x11998d0)] get { return SourceType.ALL; }
        }
        [Rva(0x1199590)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1199590); }
        [Rva(0x1199870)] public AssignAphrisRangeInfoToBB() { throw new NoImpl(0x1199870); }
    }
}
