using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyLifePoint : ActionNode
    {
        public ActionTargetType _sourceType;
        public bool _isSub;
        public string _blackboardKey;
        public bool _isReachExit;

        public override SourceType allowedSource
        {
            [Rva(0x1117950)] get { return SourceType.ALL; }
        }
        [Rva(0x1117680)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1117680); }
        [Rva(0x11178c0)] public ModifyLifePoint() { throw new NoImpl(0x11178c0); }
    }
}
