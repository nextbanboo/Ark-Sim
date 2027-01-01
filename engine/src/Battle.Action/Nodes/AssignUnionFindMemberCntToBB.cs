using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignUnionFindMemberCntToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _abilityName;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x10f3990)] get { return SourceType.ALL; }
        }
        [Rva(0x10f3750)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f3750); }
        [Rva(0x10f3900)] public AssignUnionFindMemberCntToBB() { throw new NoImpl(0x10f3900); }
    }
}
