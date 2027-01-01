using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemySkillSelectorHasTargets : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _skillName;
        public bool _checkSkillActive;
        public bool _checkSkillReady;
        public int _minTargetCount;
        public string _assignTargetCountKey;

        public override SourceType allowedSource
        {
            [Rva(0x1282d90)] get { return SourceType.ALL; }
        }
        [Rva(0x12829c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12829c0); }
        [Rva(0x1282d20)] public CheckEnemySkillSelectorHasTargets() { throw new NoImpl(0x1282d20); }
    }
}
