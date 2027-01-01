using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyEnemySkillMaxTarget : ActionNode
    {
        public ActionTargetType _targetType;
        public int _maxTarget;
        public string _skillKey;
        public bool _checkSkillActive;

        public override SourceType allowedSource
        {
            [Rva(0x1289df0)] get { return SourceType.ALL; }
        }
        [Rva(0x1289bb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1289bb0); }
        [Rva(0x1289d80)] public ModifyEnemySkillMaxTarget() { throw new NoImpl(0x1289d80); }
    }
}
