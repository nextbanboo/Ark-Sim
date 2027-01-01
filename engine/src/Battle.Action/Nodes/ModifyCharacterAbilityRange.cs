using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyCharacterAbilityRange : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;
        public string _abilityName;
        public string _rangeId;
        public bool _allowNoRangeSelector;

        public override SourceType allowedSource
        {
            [Rva(0x122e8f0)] get { return SourceType.ALL; }
        }
        [Rva(0x122e370)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122e370); }
        [Rva(0x122e890)] public ModifyCharacterAbilityRange() { throw new NoImpl(0x122e890); }
    }
}
