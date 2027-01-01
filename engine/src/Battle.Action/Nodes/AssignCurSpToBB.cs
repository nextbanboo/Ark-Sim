using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCurSpToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public bool _isRatio;
        public bool _useProgressToFull;
        public bool _useProgressToReady;
        public bool _useProgressLayer;

        public override SourceType allowedSource
        {
            [Rva(0x10e15b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e1390)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e1390); }
        [Rva(0x10e1550)] public AssignCurSpToBB() { throw new NoImpl(0x10e1550); }
    }
}
