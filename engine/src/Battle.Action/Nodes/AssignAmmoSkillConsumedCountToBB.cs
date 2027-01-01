using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAmmoSkillConsumedCountToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10dcaf0)] get { return SourceType.ALL; }
        }
        [Rva(0x10dc840)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10dc840); }
        [Rva(0x10dca60)] public AssignAmmoSkillConsumedCountToBB() { throw new NoImpl(0x10dca60); }
    }
}
