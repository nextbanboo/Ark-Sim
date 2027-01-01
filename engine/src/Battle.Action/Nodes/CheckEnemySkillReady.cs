using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemySkillReady : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _skillName;
        public bool _checkSkillActive;

        public override SourceType allowedSource
        {
            [Rva(0x1282960)] get { return SourceType.ALL; }
        }
        [Rva(0x1282730)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1282730); }
        [Rva(0x1282900)] public CheckEnemySkillReady() { throw new NoImpl(0x1282900); }
    }
}
