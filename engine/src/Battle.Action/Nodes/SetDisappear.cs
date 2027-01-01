using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetDisappear : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isDisappear;

        public override SourceType allowedSource
        {
            [Rva(0x127b4d0)] get { return SourceType.ALL; }
        }
        [Rva(0x127b310)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127b310); }
        [Rva(0x127b470)] public SetDisappear() { throw new NoImpl(0x127b470); }
    }
}
