using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHasStands : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x119af80)] get { return SourceType.ALL; }
        }
        [Rva(0x119ad30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119ad30); }
        [Rva(0x119aef0)] public CheckHasStands() { throw new NoImpl(0x119aef0); }
    }
}
