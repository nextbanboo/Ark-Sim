using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AverageHealViaHpUseAbilitySelector : ActionNode, IEffectSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _getMaxHpFromTarget;
        public bool _ignoreHealFree;
        public bool _skipModifierEvent;
        public bool _alsoEpHeal;
        public bool _useCurHp;
        public string _abilityName;
        public bool _excludeTarget;
        public string _effectKey;

        public override SourceType allowedSource
        {
            [Rva(0x119a750)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x119a7b0)] get { throw new NoImpl(0x119a7b0); }
        }
        [Rva(0x119a5f0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x119a5f0); }
        [Rva(0x1199be0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1199be0); }
        [Rva(0x119a690)] public AverageHealViaHpUseAbilitySelector() { throw new NoImpl(0x119a690); }
    }
}
