using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RecordAbilityRemainingTime : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public string _recordKey;

        public override SourceType allowedSource
        {
            [Rva(0x122f3b0)] get { return SourceType.ALL; }
        }
        [Rva(0x122f150)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122f150); }
        [Rva(0x122f340)] public RecordAbilityRemainingTime() { throw new NoImpl(0x122f340); }
    }
}
