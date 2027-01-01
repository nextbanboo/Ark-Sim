using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetCastSkillCost : ActionNode
    {
        public ActionTargetType _targetType;
        public int _value;
        public string _valueBbKey;
        public string _assignOldValueKey;

        public override SourceType allowedSource
        {
            [Rva(0x11e4430)] get { return SourceType.ALL; }
        }
        [Rva(0x11e4150)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e4150); }
        [Rva(0x11e43a0)] public SetCastSkillCost() { throw new NoImpl(0x11e43a0); }
    }
}
