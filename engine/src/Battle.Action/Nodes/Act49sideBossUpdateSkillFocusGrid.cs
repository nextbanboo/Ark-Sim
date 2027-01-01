using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossUpdateSkillFocusGrid : ActionNode
    {
        public ActionTargetType _targetType;
        public string _partName;
        public string _partNameKey;

        public override SourceType allowedSource
        {
            [Rva(0x10bc040)] get { return SourceType.ALL; }
        }
        [Rva(0x10bbd10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bbd10); }
        [Rva(0x10bbf80)] public Act49sideBossUpdateSkillFocusGrid() { throw new NoImpl(0x10bbf80); }
    }
}
