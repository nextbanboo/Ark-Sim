using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RemoveRootTileFromBB : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _specificBuffBB;
        public string _buffKey;
        public ActionTargetType _buffSource;

        public override SourceType allowedSource
        {
            [Rva(0x10eebc0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ee7e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ee7e0); }
        [Rva(0x10eeb50)] public RemoveRootTileFromBB() { throw new NoImpl(0x10eeb50); }
    }
}
