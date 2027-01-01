using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBBFromProjectile : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public string _targetBlackboardKey;
        public bool _useSnapshotProjectile;

        public override SourceType allowedSource
        {
            [Rva(0x10ddf10)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10ddf70)] get { throw new NoImpl(0x10ddf70); }
        }
        [Rva(0x10ddcd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ddcd0); }
        [Rva(0x10dde70)] public AssignBBFromProjectile() { throw new NoImpl(0x10dde70); }
    }
}
