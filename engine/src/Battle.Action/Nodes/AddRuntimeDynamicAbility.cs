using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddRuntimeDynamicAbility : ActionNode
    {
        public ActionTargetType _target;
        public string _prefabKey;
        public bool _atRoot;

        public override SourceType allowedSource
        {
            [Rva(0x1151ec0)] get { return SourceType.ALL; }
        }
        [Rva(0x1151c50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1151c50); }
        [Rva(0x1151e50)] public AddRuntimeDynamicAbility() { throw new NoImpl(0x1151e50); }
    }
}
