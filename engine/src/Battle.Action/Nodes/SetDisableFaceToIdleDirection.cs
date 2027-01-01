using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetDisableFaceToIdleDirection : ActionNode
    {
        public ActionTargetType _target;
        public string _reason;
        public bool _disabled;
        public bool _alsoTryFaceToIdle;

        public override SourceType allowedSource
        {
            [Rva(0x127b2b0)] get { return SourceType.ALL; }
        }
        [Rva(0x127b0b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127b0b0); }
        [Rva(0x127b220)] public SetDisableFaceToIdleDirection() { throw new NoImpl(0x127b220); }
    }
}
