using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Svash2RemoveCardOverrideByCardUid : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x111a8e0)] get { return SourceType.ALL; }
        }
        [Rva(0x111a6b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x111a6b0); }
        [Rva(0x111a870)] public Svash2RemoveCardOverrideByCardUid() { throw new NoImpl(0x111a870); }
    }
}
