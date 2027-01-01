using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateEffectOnProjectile : ActionNode, IEffectSource
    {
        public string _effectKey;
        public bool _loadDirectionFromBB;
        public SharedConsts.Direction _direction;
        public bool _useAsParent;
        public bool _hookProjectileEffectReplacePairs;
        public bool _useCollisionTarget;

        public bool useAsParent
        {
            [Rva(0x115ada0)] get { return _useAsParent; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x115ad40)] get { return SourceType.ALL; }
        }
        [Rva(0x115ac10)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x115ac10); }
        [Rva(0x115a850)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x115a850); }
        [Rva(0x115acb0)] public CreateEffectOnProjectile() { throw new NoImpl(0x115acb0); }
    }
}
