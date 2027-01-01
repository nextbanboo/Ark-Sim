using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchRallyPointCategory : ActionNode
    {
        public EntityCategory _category;

        public override SourceType allowedSource
        {
            [Rva(0x111adc0)] get { return SourceType.ALL; }
        }
        [Rva(0x111abc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x111abc0); }
        [Rva(0x111ad60)] public SwitchRallyPointCategory() { throw new NoImpl(0x111ad60); }
    }
}
