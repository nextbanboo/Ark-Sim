using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAmmoSkillMaxCountToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public bool originalMaxCount;

        public override SourceType allowedSource
        {
            [Rva(0x10ef9d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ef720)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ef720); }
        [Rva(0x10ef940)] public AssignAmmoSkillMaxCountToBB() { throw new NoImpl(0x10ef940); }
    }
}
