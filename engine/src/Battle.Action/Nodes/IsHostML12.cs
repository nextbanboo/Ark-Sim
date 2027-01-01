using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsHostML12 : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x11bbfe0)] get { return SourceType.ALL; }
        }
        [Rva(0x11bbda0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bbda0); }
        [Rva(0x11bbf50)] public IsHostML12() { throw new NoImpl(0x11bbf50); }
    }
}
