using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckModifierDirectionOffset : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public bool _targetToSource;
        public bool _exceptThisOffset;
        public GridPosition _offset;

        public override SourceType allowedSource
        {
            [Rva(0x11b07c0)] get { return SourceType.ALL; }
        }
        [Rva(0x11b0500)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b0500); }
        [Rva(0x11b0750)] public CheckModifierDirectionOffset() { throw new NoImpl(0x11b0750); }
    }
}
