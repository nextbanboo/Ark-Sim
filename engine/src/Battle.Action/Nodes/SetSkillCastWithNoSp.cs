using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetSkillCastWithNoSp : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _noSp;

        public override SourceType allowedSource
        {
            [Rva(0x11e4970)] get { return SourceType.ALL; }
        }
        [Rva(0x11e4760)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e4760); }
        [Rva(0x11e4900)] public SetSkillCastWithNoSp() { throw new NoImpl(0x11e4900); }
    }
}
