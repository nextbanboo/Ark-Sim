using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignRootTileBlackBoardValueToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _tileBBKey;
        public bool _isStringKey;
        public string _valueKey;

        public override SourceType allowedSource
        {
            [Rva(0x11f23f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f2180)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f2180); }
        [Rva(0x11f2380)] public AssignRootTileBlackBoardValueToBB() { throw new NoImpl(0x11f2380); }
    }
}
