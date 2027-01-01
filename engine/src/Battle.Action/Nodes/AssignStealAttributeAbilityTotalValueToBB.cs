using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignStealAttributeAbilityTotalValueToBB : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public bool _useFirstActiveAbility;
        public bool _assignStealMaxValue;
        public const string MAX_VALUE_STR = "max_steal_value";

        public override SourceType allowedSource
        {
            [Rva(0x121e4d0)] get { return SourceType.ALL; }
        }
        [Rva(0x121e160)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121e160); }
        [Rva(0x121e440)] public AssignStealAttributeAbilityTotalValueToBB() { throw new NoImpl(0x121e440); }
    }
}
