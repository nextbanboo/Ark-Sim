using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideSunmaoTrapSkillTriggered : ActionNode
    {
        public ActionTargetType _targetType;
        public string _skillMarkKey;

        public override SourceType allowedSource
        {
            [Rva(0x10bf020)] get { return SourceType.ALL; }
        }
        [Rva(0x10bed10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bed10); }
        [Rva(0x10bef90)] public Act49sideSunmaoTrapSkillTriggered() { throw new NoImpl(0x10bef90); }
    }
}
