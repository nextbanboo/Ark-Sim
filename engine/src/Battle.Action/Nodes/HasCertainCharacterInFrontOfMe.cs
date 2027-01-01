using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HasCertainCharacterInFrontOfMe : ActionNode
    {
        public string _characterKey;
        public ActionTargetType _source;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x125f2a0)] get { return SourceType.ALL; }
        }
        [Rva(0x125eea0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125eea0); }
        [Rva(0x125f240)] public HasCertainCharacterInFrontOfMe() { throw new NoImpl(0x125f240); }
    }
}
