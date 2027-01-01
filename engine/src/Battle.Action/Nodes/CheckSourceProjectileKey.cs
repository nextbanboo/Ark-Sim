using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckSourceProjectileKey : ActionNode
    {
        public string _projectileKey;

        public override SourceType allowedSource
        {
            [Rva(0x11b0f60)] get { return SourceType.ALL; }
        }
        [Rva(0x11b0da0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b0da0); }
        [Rva(0x11b0ed0)] public CheckSourceProjectileKey() { throw new NoImpl(0x11b0ed0); }
    }
}
