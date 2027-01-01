using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageSplit : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _targetType;
        public Modifier.SourceAttackType _attackType;

        public override SourceType allowedSource
        {
            [Rva(0x1175040)] get { return SourceType.FROM_BUFF; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x11750a0)] get { throw new NoImpl(0x11750a0); }
        }
        [Rva(0x1174bb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1174bb0); }
        [Rva(0x1174f70)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x1174fd0)] public DamageSplit() { throw new NoImpl(0x1174fd0); }
    }
}
