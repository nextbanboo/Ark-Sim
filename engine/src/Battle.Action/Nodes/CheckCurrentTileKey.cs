using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCurrentTileKey : ActionNode
    {
        public ActionTargetType _targetType;
        public List<string> _tileKey;
        public bool _isExclude;

        public override SourceType allowedSource
        {
            [Rva(0x1222200)] get { return SourceType.ALL; }
        }
        [Rva(0x1221fd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1221fd0); }
        [Rva(0x1222190)] public CheckCurrentTileKey() { throw new NoImpl(0x1222190); }
    }
}
