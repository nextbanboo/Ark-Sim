using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeDeifyModeRegisterDeifyTrap : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11cda30)] get { return SourceType.ALL; }
        }
        [Rva(0x11cd7d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cd7d0); }
        [Rva(0x11cd9c0)] public RoguelikeDeifyModeRegisterDeifyTrap() { throw new NoImpl(0x11cd9c0); }
    }
}
