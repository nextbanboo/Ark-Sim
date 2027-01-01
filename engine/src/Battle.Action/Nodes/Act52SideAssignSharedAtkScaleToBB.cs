using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideAssignSharedAtkScaleToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _baseScaleBBKey;
        public float _baseScale;
        public string _outBBKey;
        public bool _writeBaseWhenNotInArea;

        public override SourceType allowedSource
        {
            [Rva(0x10c41c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10c3dd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c3dd0); }
        [Rva(0x10c4100)] public Act52SideAssignSharedAtkScaleToBB() { throw new NoImpl(0x10c4100); }
    }
}
