using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDamageType : ActionNode
    {
        public bool _checkAttackInfo;
        public DamageType _damageType;

        public override SourceType allowedSource
        {
            [Rva(0x120cb60)] get { return SourceType.ALL; }
        }
        [Rva(0x120ca50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120ca50); }
        [Rva(0x120caf0)] public CheckDamageType() { throw new NoImpl(0x120caf0); }
    }
}
