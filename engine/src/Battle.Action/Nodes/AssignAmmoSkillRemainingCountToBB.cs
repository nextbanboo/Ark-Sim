using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAmmoSkillRemainingCountToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10dce00)] get { return SourceType.ALL; }
        }
        [Rva(0x10dcb50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10dcb50); }
        [Rva(0x10dcd70)] public AssignAmmoSkillRemainingCountToBB() { throw new NoImpl(0x10dcd70); }
    }
}
