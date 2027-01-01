using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleDropResource : ActionNode
    {
        public string _poolKeyBB;
        public string _countBB;

        public override SourceType allowedSource
        {
            [Rva(0x118b280)] get { return SourceType.ALL; }
        }
        [Rva(0x118b040)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118b040); }
        [Rva(0x118b1d0)] public HalfIdleDropResource() { throw new NoImpl(0x118b1d0); }
    }
}
