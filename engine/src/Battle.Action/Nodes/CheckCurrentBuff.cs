using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCurrentBuff : ActionNode
    {
        public string _buffKey;
        public bool _checkBuffSource;
        public ActionTargetType _buffSource;

        public bool checkBuffSource
        {
            [Rva(0x120c620)] get { return _checkBuffSource; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x120c5c0)] get { return SourceType.ALL; }
        }
        [Rva(0x120c400)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120c400); }
        [Rva(0x120c550)] public CheckCurrentBuff() { throw new NoImpl(0x120c550); }
    }
}
