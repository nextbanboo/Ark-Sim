using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RegisterMagicCircuitRoute : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11ac2c0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ac100)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ac100); }
        [Rva(0x11ac250)] public RegisterMagicCircuitRoute() { throw new NoImpl(0x11ac250); }
    }
}
