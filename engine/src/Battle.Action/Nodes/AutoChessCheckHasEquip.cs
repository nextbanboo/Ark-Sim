using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessCheckHasEquip : ActionNode
    {
        public ActionTargetType _target;
        public string _equipChessId;
        public string _equipChessIdBlackboardKey;
        public bool _checkAllSamePlayerIndex;
        public bool _excludeTarget;

        public override SourceType allowedSource
        {
            [Rva(0x10cdd10)] get { return SourceType.ALL; }
        }
        [Rva(0x10cd710)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cd710); }
        [Rva(0x10cdae0)] public bool _CheckHasEquip(int instId, string equipChessId) { throw new NoImpl(0x10cdae0); }
        [Rva(0x10cdcb0)] public AutoChessCheckHasEquip() { throw new NoImpl(0x10cdcb0); }
    }
}
