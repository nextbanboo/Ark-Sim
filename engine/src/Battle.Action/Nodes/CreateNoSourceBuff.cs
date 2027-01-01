using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateNoSourceBuff : ActionNode, IBuffSource, ICreateBuffNode
    {
        public BuffData _buff;
        public ActionTargetType _buffOwner;
        public bool _isDerivedBuff;

        public override SourceType allowedSource
        {
            [Rva(0x1111aa0)] get { return SourceType.ALL; }
        }
        [Rva(0x11117c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=GetActionTarget(ref snapshot,_buffOwner);if(t==null)return false;var b=t.AddBuff(_buff,null,null,new Blackboard(blackboard),null,null,null);if(_isDerivedBuff)Buff.AddDerivedBuffSafe(snapshot.buff,b,true);return true; }
        [Rva(0x1111960)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1111960); }
        [Rva(0x11119f0)] public CreateNoSourceBuff() { throw new NoImpl(0x11119f0); }
    }
}
