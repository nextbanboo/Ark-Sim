using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToHost : ActionNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public BuffData _buffData;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x10fae70)] get { return SourceType.ALL; }
        }
        [Rva(0x10faae0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_sourceType) as Unit;if(u==null)return false;var host=u.FetchHost();if(host==null)return false;var bb=new Blackboard(blackboard);var b=host.AddBuff(_buffData,u,snapshot.buff.ability,bb,null,null,null);if(_isDerivedBuff)Buff.AddDerivedBuffSafe(snapshot.buff,b,_finishDerivedBuffIfParentFinish);return true; }
        [Rva(0x10fad60)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fad60); }
        [Rva(0x10fae00)] public CreateBuffToHost() { throw new NoImpl(0x10fae00); }
    }
}
