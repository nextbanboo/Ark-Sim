using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateAttackElementDamageScale : ActionNode
    {
        public ActionTargetType _targetType;
        public string _epDamageRatioKey;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x117e420)] get { return SourceType.ALL; }
        }
        [Rva(0x117e160)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117e160); }
        [Rva(0x117e370)] public UpdateAttackElementDamageScale() { throw new NoImpl(0x117e370); }
    }
}
