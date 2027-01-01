using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTileBlackboardHasKey : ActionNode
    {
        public bool _useTargetRoottile;
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public bool _isNumeric;

        public override SourceType allowedSource
        {
            [Rva(0x11f8f90)] get { return SourceType.ALL; }
        }
        [Rva(0x11f8d80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f8d80); }
        [Rva(0x11f8f30)] public CheckTileBlackboardHasKey() { throw new NoImpl(0x11f8f30); }
    }
}
