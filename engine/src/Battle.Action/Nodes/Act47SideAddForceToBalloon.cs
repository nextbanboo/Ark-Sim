using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act47SideAddForceToBalloon : ActionNode
    {
        public int _force;
        public string _forceKey;
        public bool _isUpForce;
        public ActionTargetType _targetType;
        public bool _updateOldTileVal;
        public bool _isMinus;
        public string _tileKeyCol;
        public string _tileKeyRow;

        public override SourceType allowedSource
        {
            [Rva(0x1094990)] get { return SourceType.ALL; }
        }
        [Rva(0x10944c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10944c0); }
        [Rva(0x1094870)] public Act47SideAddForceToBalloon() { throw new NoImpl(0x1094870); }
    }
}
