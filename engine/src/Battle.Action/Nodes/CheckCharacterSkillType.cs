using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterSkillType : ActionNode
    {
        public SkillType _skillType;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x12218e0)] get { return SourceType.ALL; }
        }
        [Rva(0x12216c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12216c0); }
        [Rva(0x1221870)] public CheckCharacterSkillType() { throw new NoImpl(0x1221870); }
    }
}
