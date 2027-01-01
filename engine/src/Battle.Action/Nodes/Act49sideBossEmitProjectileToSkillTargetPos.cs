using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossEmitProjectileToSkillTargetPos : ActionNode, IProjectileSource
    {
        public ActionTargetType _targetType;
        public string _projectileKey;
        public string _skillName;

        public override SourceType allowedSource
        {
            [Rva(0x10b8d90)] get { return SourceType.ALL; }
        }
        [Rva(0x10b8880)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b8880); }
        [Rva(0x10b8c30)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x10b8c30); }
        [Rva(0x10b8cd0)] public Act49sideBossEmitProjectileToSkillTargetPos() { throw new NoImpl(0x10b8cd0); }
    }
}
