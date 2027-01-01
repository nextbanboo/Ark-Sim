using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyCacheAtkDamageFromBuff : ApplyDamage
    {
        public string _damageScaleKey;

        public override SourceType allowedSource
        {
            [Rva(0x1153c20)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1153770)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1153770); }
        [Rva(0x1153b90)] public ApplyCacheAtkDamageFromBuff() { throw new NoImpl(0x1153b90); }
    }
}
