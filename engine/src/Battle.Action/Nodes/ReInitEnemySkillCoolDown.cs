using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ReInitEnemySkillCoolDown : ActionNode
    {
        public string _skillName;
        public ActionTargetType _ownerType;
        public bool _checkSkillActive;
        public bool _onlyResetCD;
        public bool _waitFirstPeriod;

        public override SourceType allowedSource
        {
            [Rva(0x122f0f0)] get { return SourceType.ALL; }
        }
        [Rva(0x122ee90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122ee90); }
        [Rva(0x122f090)] public ReInitEnemySkillCoolDown() { throw new NoImpl(0x122f090); }
    }
}
