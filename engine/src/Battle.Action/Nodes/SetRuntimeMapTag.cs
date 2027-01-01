using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetRuntimeMapTag : ActionNode
    {
        public string _tag;
        public bool _isSet;

        public override SourceType allowedSource
        {
            [Rva(0x128c160)] get { return SourceType.ALL; }
        }
        [Rva(0x128bff0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128bff0); }
        [Rva(0x128c0d0)] public SetRuntimeMapTag() { throw new NoImpl(0x128c0d0); }
    }
}
