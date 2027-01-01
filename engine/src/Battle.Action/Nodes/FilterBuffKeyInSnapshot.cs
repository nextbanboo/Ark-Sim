using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterBuffKeyInSnapshot : ActionNode
    {
        public string _key;
        public bool _mainBuff;

        public override SourceType allowedSource
        {
            [Rva(0x119b5f0)] get { return SourceType.ALL; }
        }
        [Rva(0x119b4c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119b4c0); }
        [Rva(0x119b590)] public FilterBuffKeyInSnapshot() { throw new NoImpl(0x119b590); }
    }
}
