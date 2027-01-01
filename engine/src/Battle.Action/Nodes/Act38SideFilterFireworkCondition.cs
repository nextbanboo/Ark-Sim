using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act38SideFilterFireworkCondition : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;
        public bool _checkType;
        public FireworkData.FireworkType _fireworkType;
        public bool _checkLevel;
        public int _fireworkLevel;

        public override SourceType allowedSource
        {
            [Rva(0x10b1c20)] get { return SourceType.ALL; }
        }
        [Rva(0x10b1a00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b1a00); }
        [Rva(0x10b1b90)] public Act38SideFilterFireworkCondition() { throw new NoImpl(0x10b1b90); }
    }
}
