using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBlackboardHasKey : ActionNode
    {
        public string _blackboardKey;
        public ActionBlackboardSource _blackboardSource;
        public ActionBlackboardKeySource _keySource;
        public ActionTargetType _keyTargetType;

        public override SourceType allowedSource
        {
            [Rva(0x11f4eb0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f4be0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f4be0); }
        [Rva(0x11f4e50)] public CheckBlackboardHasKey() { throw new NoImpl(0x11f4e50); }
    }
}
