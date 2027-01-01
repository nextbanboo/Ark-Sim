using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ExtendAbilityCooldown : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public string _extendTimeKey;
        public bool _waitFirstPeriod;
        public bool _keepPassedTime;

        public override SourceType allowedSource
        {
            [Rva(0x122b220)] get { return SourceType.ALL; }
        }
        [Rva(0x122af20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122af20); }
        [Rva(0x122b160)] public ExtendAbilityCooldown() { throw new NoImpl(0x122b160); }
    }
}
