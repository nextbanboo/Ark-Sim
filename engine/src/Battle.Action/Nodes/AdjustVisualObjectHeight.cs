using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AdjustVisualObjectHeight : ActionNode
    {
        public ActionTargetType _ownerType;
        public float _newHeight;
        public bool _isDelta;

        public override SourceType allowedSource
        {
            [Rva(0x126a770)] get { return SourceType.ALL; }
        }
        [Rva(0x126a550)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126a550); }
        [Rva(0x126a700)] public AdjustVisualObjectHeight() { throw new NoImpl(0x126a700); }
    }
}
