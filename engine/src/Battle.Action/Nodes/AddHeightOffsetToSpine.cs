using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddHeightOffsetToSpine : ActionNode
    {
        public ActionTargetType _target;
        public float _offset;
        public bool _instant;
        public string _blackboardKey;
        public bool isSet;

        public override SourceType allowedSource
        {
            [Rva(0x126a270)] get { return SourceType.ALL; }
        }
        [Rva(0x126a030)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126a030); }
        [Rva(0x126a1e0)] public AddHeightOffsetToSpine() { throw new NoImpl(0x126a1e0); }
    }
}
