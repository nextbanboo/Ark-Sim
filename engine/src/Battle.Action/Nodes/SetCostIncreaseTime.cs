using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetCostIncreaseTime : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _blackboardKey;
        public float _costIncreaseTime;

        public override SourceType allowedSource
        {
            [Rva(0x1119680)] get { return SourceType.ALL; }
        }
        [Rva(0x1119460)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1119460); }
        [Rva(0x11195e0)] public SetCostIncreaseTime() { throw new NoImpl(0x11195e0); }
    }
}
