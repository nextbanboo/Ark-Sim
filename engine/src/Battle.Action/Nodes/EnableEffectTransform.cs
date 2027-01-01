using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnableEffectTransform : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _enabled;

        public override SourceType allowedSource
        {
            [Rva(0x115e610)] get { return SourceType.ALL; }
        }
        [Rva(0x115e430)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x115e430); }
        [Rva(0x115e5b0)] public EnableEffectTransform() { throw new NoImpl(0x115e5b0); }
    }
}
