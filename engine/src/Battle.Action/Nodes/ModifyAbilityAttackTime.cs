using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyAbilityAttackTime : ActionNode
    {
        public string _bbKey;
        public float _value;
        public bool _useOtherAbility;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x122d810)] get { return SourceType.ALL; }
        }
        [Rva(0x122d460)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122d460); }
        [Rva(0x122d780)] public ModifyAbilityAttackTime() { throw new NoImpl(0x122d780); }
    }
}
