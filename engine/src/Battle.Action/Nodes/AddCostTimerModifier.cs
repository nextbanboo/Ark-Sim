using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddCostTimerModifier : ActionNode
    {
        public ActionTargetType _sourceType;
        public float _value;
        public string _blackboardKey;
        public int _priority;
        public bool _costAddLocked;
        public string _costAddLockedBB;

        public override SourceType allowedSource
        {
            [Rva(0x1105790)] get { return SourceType.ALL; }
        }
        [Rva(0x1105570)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1105570); }
        [Rva(0x1105720)] public AddCostTimerModifier() { throw new NoImpl(0x1105720); }
    }
}
