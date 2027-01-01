using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateFrictionFactor : ActionNode
    {
        public ActionTargetType _target;
        public float _frictionFactor;
        public bool _restoreFrictionFactor;

        public override SourceType allowedSource
        {
            [Rva(0x11c4da0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c4ba0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c4ba0); }
        [Rva(0x11c4d40)] public UpdateFrictionFactor() { throw new NoImpl(0x11c4d40); }
    }
}
