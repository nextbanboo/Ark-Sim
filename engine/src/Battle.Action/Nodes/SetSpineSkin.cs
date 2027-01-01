using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetSpineSkin : ActionNode
    {
        public ActionTargetType _target;
        public string _skinKey;
        public bool _failIfUnchanged;

        public override SourceType allowedSource
        {
            [Rva(0x1165e80)] get { return SourceType.ALL; }
        }
        [Rva(0x1165a80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1165a80); }
        [Rva(0x1165c10)] public static bool _IsCurrentSpineSkin(Unit target, string skinKey) { throw new NoImpl(0x1165c10); }
        [Rva(0x1165e20)] public SetSpineSkin() { throw new NoImpl(0x1165e20); }
    }
}
