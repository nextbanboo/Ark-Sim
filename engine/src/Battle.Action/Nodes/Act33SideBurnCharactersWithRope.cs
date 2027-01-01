using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act33SideBurnCharactersWithRope : ActionNode
    {
        public DamageType _damageType;
        public string _damageKey;
        public ActionTargetType _sourceType;
        public bool _isFixedEpDamage;
        public ElementType _elementDamageType;
        public string _fixedEpDamageKey;

        public bool isFixedEpDamage
        {
            [Rva(0x10ae950)] get { return _isFixedEpDamage; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x10ae8f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ae530)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ae530); }
        [Rva(0x10ae850)] public Act33SideBurnCharactersWithRope() { throw new NoImpl(0x10ae850); }
    }
}
