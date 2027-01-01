using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckContainsDerviedBuff : ActionNode
    {
        public string _derviedBuffKey;

        public override SourceType allowedSource
        {
            [Rva(0x120b370)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x120b250)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;return b!=null && (string.IsNullOrEmpty(_derviedBuffKey)?b.ContainsAnyDerivedBuff():b.ContainsDerivedBuff(_derviedBuffKey)); }
        [Rva(0x120b310)] public CheckContainsDerviedBuff() { throw new NoImpl(0x120b310); }
    }
}
