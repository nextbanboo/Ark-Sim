using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ReplaceAbilityDamageType : ActionNode
    {
        public ActionTargetType _targetType;
        public int[] _modes;
        public DamageType _damageType;

        public override SourceType allowedSource
        {
            [Rva(0x117a1f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1179fd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1179fd0); }
        [Rva(0x117a180)] public ReplaceAbilityDamageType() { throw new NoImpl(0x117a180); }
    }
}
