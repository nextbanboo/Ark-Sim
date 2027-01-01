using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyOverlapSourceId : ActionNode
    {
        public ActionTargetType _target;
        public string _sourceId;
        public bool _isRemove;
        public bool _useBlackboardId;

        public override SourceType allowedSource
        {
            [Rva(0x1277330)] get { return SourceType.ALL; }
        }
        [Rva(0x1277130)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1277130); }
        [Rva(0x12772d0)] public ModifyOverlapSourceId() { throw new NoImpl(0x12772d0); }
    }
}
