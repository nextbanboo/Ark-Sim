using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyCostIncreaseTime : ActionNode
    {
        public bool _isMulOtherwiseDiv;
        public ActionTargetType _sourceType;
        public string _blackboardKey;
        public float _deltaCostIncreaseTime;

        public override SourceType allowedSource
        {
            [Rva(0x1117390)] get { return SourceType.ALL; }
        }
        [Rva(0x1117180)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1117180); }
        [Rva(0x11172f0)] public ModifyCostIncreaseTime() { throw new NoImpl(0x11172f0); }
    }
}
