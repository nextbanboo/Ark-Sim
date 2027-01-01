using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreatePreviewCursor : ActionNode
    {
        public ActionTargetType _target;
        public bool _targetAsStart;

        public override SourceType allowedSource
        {
            [Rva(0x1283bd0)] get { return SourceType.ALL; }
        }
        [Rva(0x1283820)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1283820); }
        [Rva(0x1283b60)] public CreatePreviewCursor() { throw new NoImpl(0x1283b60); }
    }
}
