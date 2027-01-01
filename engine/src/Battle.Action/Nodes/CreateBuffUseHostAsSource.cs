using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffUseHostAsSource : ActionNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public BuffData _buffData;
        public bool _createOnTargetHost;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x10fd610)] get { return SourceType.ALL; }
        }
        [Rva(0x10fd1e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_sourceType) as Unit;if(u==null)return false;var host=u.FetchHost();if(host==null)return false;var t=GetActionTarget(ref snapshot,_targetType);if(t==null)return false;if(_createOnTargetHost){t=(t as Unit)?.FetchHost();if(t==null)return false;}
            var bb=new Blackboard(blackboard);var b=t.AddBuff(_buffData,host,snapshot.buff.ability,bb,null,null,null);if(_isDerivedBuff)Buff.AddDerivedBuffSafe(snapshot.buff,b,_finishDerivedBuffIfParentFinish);return true; }
        [Rva(0x10fd500)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fd500); }
        [Rva(0x10fd5a0)] public CreateBuffUseHostAsSource() { throw new NoImpl(0x10fd5a0); }
    }
}
