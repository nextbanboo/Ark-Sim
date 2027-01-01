using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleTriggerIrrigate : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _envSystemKey;
        public bool _firstIrrigate;

        public override SourceType allowedSource
        {
            [Rva(0x1190c00)] get { return SourceType.ALL; }
        }
        [Rva(0x11908c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11908c0); }
        [Rva(0x1190b70)] public HalfIdleTriggerIrrigate() { throw new NoImpl(0x1190b70); }
    }
}
