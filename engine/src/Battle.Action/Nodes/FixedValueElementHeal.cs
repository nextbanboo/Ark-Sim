using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FixedValueElementHeal : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public bool _ignoreHealFree;
        public string _valueKey;
        public string[] _scaleUpKeys;
        public bool _isCont;

        public override SourceType allowedSource
        {
            [Rva(0x119d690)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x119d6f0)] get { throw new NoImpl(0x119d6f0); }
        }
        [Rva(0x119d200)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119d200); }
        [Rva(0x119d5c0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x119d620)] public FixedValueElementHeal() { throw new NoImpl(0x119d620); }
    }
}
