using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyAnimatorHookerExcludeKey : ActionNode
    {
        public ActionTargetType _target;
        public string[] _excludeAnimKeys;
        public bool _isOverwrite;

        public override SourceType allowedSource
        {
            [Rva(0x1275810)] get { return SourceType.ALL; }
        }
        [Rva(0x1275590)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1275590); }
        [Rva(0x12757b0)] public ModifyAnimatorHookerExcludeKey() { throw new NoImpl(0x12757b0); }
    }
}
