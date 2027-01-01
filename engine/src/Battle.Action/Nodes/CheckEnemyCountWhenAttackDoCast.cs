using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyCountWhenAttackDoCast : ActionNode
    {
        public ActionTargetType _ownerType;
        public CompareType _condType;
        public string _countKey;
        public bool _checkSkillAbility;

        public override SourceType allowedSource
        {
            [Rva(0x120df50)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x120dc00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120dc00); }
        [Rva(0x120deb0)] public CheckEnemyCountWhenAttackDoCast() { throw new NoImpl(0x120deb0); }
    }
}
