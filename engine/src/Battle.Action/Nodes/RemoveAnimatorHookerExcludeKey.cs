using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RemoveAnimatorHookerExcludeKey : ActionNode
    {
        public ActionTargetType _target;
        public string[] _excludeAnimKeys;

        public override SourceType allowedSource
        {
            [Rva(0x1278390)] get { return SourceType.ALL; }
        }
        [Rva(0x1278120)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1278120); }
        [Rva(0x1278330)] public RemoveAnimatorHookerExcludeKey() { throw new NoImpl(0x1278330); }
    }
}
