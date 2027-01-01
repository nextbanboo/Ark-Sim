using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageSplitToBuffKeySources : ActionNode, IDamageOrHealSourceNode, IEffectSource
    {
        public ActionTargetType _targetType;
        public Modifier.SourceAttackType _attackType;
        public string _buffKey;
        public string _hitEffectKey;

        public override SourceType allowedSource
        {
            [Rva(0x1174af0)] get { return SourceType.FROM_BUFF; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1174b50)] get { throw new NoImpl(0x1174b50); }
        }
        [Rva(0x1173d70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1173d70); }
        [Rva(0x1174720)] public Modifier _CreateSplitModifier(FP damage, Entity target) { throw new NoImpl(0x1174720); }
        [Rva(0x1174990)] public bool _TargetValid(Entity entity) { throw new NoImpl(0x1174990); }
        [Rva(0x11746c0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x1174620)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1174620); }
        [Rva(0x1174a80)] public DamageSplitToBuffKeySources() { throw new NoImpl(0x1174a80); }
    }
}
