using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossRegisterDefaultSkillFocusGrid : ActionNode
    {
        public ActionTargetType _targetType;
        public string _partName;
        public string _defaultPosKey;
        public string _partNameKey;

        public override SourceType allowedSource
        {
            [Rva(0x10bb2a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10baeb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10baeb0); }
        [Rva(0x10bb1c0)] public Act49sideBossRegisterDefaultSkillFocusGrid() { throw new NoImpl(0x10bb1c0); }
    }
}
