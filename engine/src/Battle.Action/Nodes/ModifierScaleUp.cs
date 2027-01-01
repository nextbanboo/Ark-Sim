using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifierScaleUp : ActionNode
    {
        public string _scaleKey;

        public override SourceType allowedSource
        {
            [Rva(0x11bfb80)] get { return SourceType.ALL; }
        }
        [Rva(0x11bf910)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bf910); }
        [Rva(0x11bfb20)] public ModifierScaleUp() { throw new NoImpl(0x11bfb20); }
    }
}
