using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnsureFeverSystem : ActionNode
    {
        public string _feverKey;

        public override SourceType allowedSource
        {
            [Rva(0x1185440)] get { return SourceType.ALL; }
        }
        [Rva(0x11852b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11852b0); }
        [Rva(0x11853b0)] public EnsureFeverSystem() { throw new NoImpl(0x11853b0); }
    }
}
