using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForceUpdateRange : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1271f50)] get { return SourceType.ALL; }
        }
        [Rva(0x1271c70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(snapshot.buff==null||snapshot.buff.ability==null||snapshot.buff.ability.selector==null)return false;var s=snapshot.buff.ability.selector as RangeSelector;if(s==null||s.range==null)return false;s.range.UpdateRangeByOptions(default);return true; }
        [Rva(0x1271ef0)] public ForceUpdateRange() { throw new NoImpl(0x1271ef0); }
    }
}
