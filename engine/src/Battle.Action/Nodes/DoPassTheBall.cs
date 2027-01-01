using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DoPassTheBall : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1182dc0)] get { return SourceType.ALL; }
        }
        [Rva(0x1182bf0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1182bf0); }
        [Rva(0x1182d50)] public DoPassTheBall() { throw new NoImpl(0x1182d50); }
    }
}
