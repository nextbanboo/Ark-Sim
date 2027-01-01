using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckUnitInAttackState : ActionNode
    {
        public ActionTargetType _ownerType;
        public bool _isUnset;

        public override SourceType allowedSource
        {
            [Rva(0x1229380)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1229160)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1229160); }
        [Rva(0x1229310)] public CheckUnitInAttackState() { throw new NoImpl(0x1229310); }
    }
}
