using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HealCurrentGiantBossViaMaxHpRatio : ActionNode, IDamageOrHealSourceNode
    {
        public bool _canGeneralShield;

        public override SourceType allowedSource
        {
            [Rva(0x119f220)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x119f280)] get { throw new NoImpl(0x119f280); }
        }
        [Rva(0x119ec80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119ec80); }
        [Rva(0x119ef40)] public void PreprocessForProjectile(Entity source) { throw new NoImpl(0x119ef40); }
        [Rva(0x119efa0)] public Enemy _GetCurrentGiantBoss() { throw new NoImpl(0x119efa0); }
        [Rva(0x119f1c0)] public HealCurrentGiantBossViaMaxHpRatio() { throw new NoImpl(0x119f1c0); }
    }
}
