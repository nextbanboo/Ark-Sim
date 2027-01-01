using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AdvancedHealViaDamage : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _owner;
        public string _healAbilityName;
        public string _scaleKey;

        public override SourceType allowedSource
        {
            [Rva(0x1198480)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x11984e0)] get { throw new NoImpl(0x11984e0); }
        }
        [Rva(0x1198010)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1198010); }
        [Rva(0x11983c0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x1198420)] public AdvancedHealViaDamage() { throw new NoImpl(0x1198420); }
    }
}
