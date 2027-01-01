using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForceEnterSkillOverloadProgress : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11dff70)] get { return SourceType.ALL; }
        }
        [Rva(0x11dfd60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dfd60); }
        [Rva(0x11dff00)] public ForceEnterSkillOverloadProgress() { throw new NoImpl(0x11dff00); }
    }
}
