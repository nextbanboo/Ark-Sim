using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HasTileAlongDirection : ActionNode
    {
        public bool _isGravity;
        public List<string> _tileKeyList;

        public override SourceType allowedSource
        {
            [Rva(0x1218c80)] get { return SourceType.ALL; }
        }
        [Rva(0x1218860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1218860); }
        [Rva(0x1218c20)] public HasTileAlongDirection() { throw new NoImpl(0x1218c20); }
    }
}
