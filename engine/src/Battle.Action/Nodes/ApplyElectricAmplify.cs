using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyElectricAmplify : ActionNode
    {
        public ActionTargetType _target;
        public FP _amplitude;
        public bool _add;

        public override SourceType allowedSource
        {
            [Rva(0x11dcb80)] get { return SourceType.ALL; }
        }
        [Rva(0x11dc930)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dc930); }
        [Rva(0x11dcb20)] public ApplyElectricAmplify() { throw new NoImpl(0x11dcb20); }
    }
}
