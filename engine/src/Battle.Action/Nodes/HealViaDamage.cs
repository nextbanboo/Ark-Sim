using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HealViaDamage : ActionNode, IDamageOrHealSourceNode
    {
        public bool _filterModifierCancelled;
        public HealType _healType;

        public override SourceType allowedSource
        {
            [Rva(0x11a1160)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x11a11c0)] get { throw new NoImpl(0x11a11c0); }
        }
        [Rva(0x11a0c50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a0c50); }
        [Rva(0x11a10a0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x11a1100)] public HealViaDamage() { throw new NoImpl(0x11a1100); }

        public enum HealType
        {
            FIXED = 0,
            DAMAGE_SCALE = 1,
        }
    }
}
