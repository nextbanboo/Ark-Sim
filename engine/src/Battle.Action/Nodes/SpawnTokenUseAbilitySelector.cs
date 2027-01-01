using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpawnTokenUseAbilitySelector : ActionNode, IEffectSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public AdvancedCharacterInst _tokenToSpawn;
        public string _tileEffect;
        public bool _tileHoldEffect;
        public bool _force;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x1292f80)] get { return SourceType.ALL; }
        }
        [Rva(0x1292920)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1292920); }
        [Rva(0x1292e30)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1292e30); }
        [Rva(0x1292ed0)] public SpawnTokenUseAbilitySelector() { throw new NoImpl(0x1292ed0); }
    }
}
