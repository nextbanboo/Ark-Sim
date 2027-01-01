using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsDamage : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11bb8c0)] get { return SourceType.ALL; }
        }
        [Rva(0x11bb7a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.modifier.isDamage; }
        [Rva(0x11bb860)] public IsDamage() { throw new NoImpl(0x11bb860); }
    }
}
