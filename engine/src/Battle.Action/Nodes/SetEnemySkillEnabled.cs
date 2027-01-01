using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetEnemySkillEnabled : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _skillName;
        public bool _isEnabled;
        public bool _checkSkillActive;

        public override SourceType allowedSource
        {
            [Rva(0x128bf90)] get { return SourceType.ALL; }
        }
        [Rva(0x128bd20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128bd20); }
        [Rva(0x128bf20)] public SetEnemySkillEnabled() { throw new NoImpl(0x128bf20); }
    }
}
