using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyAbilityBlackboardAndCast : ActionNode
    {
        public bool _scaledByBuffGroupStackCount;
        public string _blackboardKeys;
        public string _ability;
        public bool _logStackCountToDynamicVar;

        public override SourceType allowedSource
        {
            [Rva(0x122dc20)] get { return SourceType.ALL; }
        }
        [Rva(0x122d870)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122d870); }
        [Rva(0x122dbc0)] public ModifyAbilityBlackboardAndCast() { throw new NoImpl(0x122dbc0); }
    }
}
