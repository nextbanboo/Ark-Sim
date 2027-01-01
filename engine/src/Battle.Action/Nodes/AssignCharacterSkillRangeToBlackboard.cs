using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCharacterSkillRangeToBlackboard : ActionNode
    {
        public string _blackboardKey;
        public ActionTargetType _targetType;
        public AssignTarget _assignTarget;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x1281030)] get { return SourceType.ALL; }
        }
        [Rva(0x1280bb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1280bb0); }
        [Rva(0x1280d90)] public Blackboard _GetTargetBlackboard(Blackboard blackboard, BasicSkill skill) { throw new NoImpl(0x1280d90); }
        [Rva(0x1280fd0)] public AssignCharacterSkillRangeToBlackboard() { throw new NoImpl(0x1280fd0); }

        public enum AssignTarget
        {
            BLACKBOARD = 0,
            SKILL_BLACKBOARD = 1,
            SKILL_ABILITY_BLACKBOARD = 2,
            ABILITY_BLACKBOARD_BY_NAME = 3,
        }
    }
}
