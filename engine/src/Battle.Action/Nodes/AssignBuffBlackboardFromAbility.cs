using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBuffBlackboardFromAbility : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _useTargetHost;
        public string _abilityName;
        public bool _useSkillAbility;
        public string _assignedBlackboardKey;
        public string _blackboardKeyInAbility;

        public override SourceType allowedSource
        {
            [Rva(0x10de3b0)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10de410)] get { throw new NoImpl(0x10de410); }
        }
        [Rva(0x10de020)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10de020); }
        [Rva(0x10de350)] public AssignBuffBlackboardFromAbility() { throw new NoImpl(0x10de350); }
    }
}
