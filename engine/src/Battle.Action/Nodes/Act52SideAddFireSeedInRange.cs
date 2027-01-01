using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideAddFireSeedInRange : ActionNode, IEffectSource
    {
        public ActionTargetType _targetType;
        public string _selectorAbilityName;
        public string _fireSeedAbilityName;
        public int _cnt;
        public bool _effectOnTarget;
        public string _effectKey;

        public override SourceType allowedSource
        {
            [Rva(0x10c35f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10c2f40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c2f40); }
        [Rva(0x10c3480)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x10c3480); }
        [Rva(0x10c3520)] public Act52SideAddFireSeedInRange() { throw new NoImpl(0x10c3520); }
    }
}
