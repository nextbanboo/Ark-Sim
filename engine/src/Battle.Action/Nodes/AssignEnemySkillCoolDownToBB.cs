using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEnemySkillCoolDownToBB : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _skillName;
        public bool _checkSkillActive;
        public string _outputKey;
        public bool _useInitialCooldown;

        public override SourceType allowedSource
        {
            [Rva(0x10f1250)] get { return SourceType.ALL; }
        }
        [Rva(0x10f0f90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f0f90); }
        [Rva(0x10f11f0)] public AssignEnemySkillCoolDownToBB() { throw new NoImpl(0x10f11f0); }
    }
}
