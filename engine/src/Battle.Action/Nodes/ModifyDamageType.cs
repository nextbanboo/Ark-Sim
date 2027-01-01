using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyDamageType : ActionNode
    {
        public DamageType _damageType;

        public override SourceType allowedSource
        {
            [Rva(0x1179180)] get { return SourceType.ALL; }
        }
        [Rva(0x1179080)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1179080); }
        [Rva(0x1179120)] public ModifyDamageType() { throw new NoImpl(0x1179120); }
    }
}
