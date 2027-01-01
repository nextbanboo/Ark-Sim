using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FetchEnemyHpToHost : ActionNode, IDamageOrHealSourceNode
    {
        public DamageType _damageType;

        public override SourceType allowedSource
        {
            [Rva(0x1177370)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x11773d0)] get { throw new NoImpl(0x11773d0); }
        }
        [Rva(0x11772a0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x1176d10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1176d10); }
        [Rva(0x1177300)] public FetchEnemyHpToHost() { throw new NoImpl(0x1177300); }
    }
}
