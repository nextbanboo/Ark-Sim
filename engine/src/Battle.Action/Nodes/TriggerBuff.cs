using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerBuff : ActionNode
    {
        public bool _force;
        public bool _triggerDerivedBuffs;

        public override SourceType allowedSource
        {
            [Rva(0x1103b60)] get { return SourceType.ALL; }
        }
        [Rva(0x1103930)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;if(b==null)return false;if(!_triggerDerivedBuffs)return b.Trigger(_force);var ds=b.derivedBuffs;bool result=false;int n=ds?.Count??0;for(int i=0;i<n;i++)if(ds[i].isValid)result=ds[i].Lock().Trigger(_force)||result;return result; }
        [Rva(0x1103b00)] public TriggerBuff() { throw new NoImpl(0x1103b00); }
    }
}
