using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToToken : ActionNode, IBuffSource
    {
        public ActionTargetType _sourceType;
        public bool _excludeTarget;
        public ActionTargetType _targetType;
        public BuffData _buffData;
        public bool _isDerivedBuff;
        public bool _onlyToFirstTarget;
        public bool _excludeByBuffKey;
        public string _excludeBuffKey;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x10fb420)] get { return SourceType.ALL; }
        }
        [Rva(0x10faed0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var s=GetActionTarget(ref snapshot,_sourceType) as Character;if(s==null)return false;var t=GetActionTarget(ref snapshot,_targetType);using var ls=BattleController.AllocateEntityList_DISPOSE();s.FetchTokenOrHost(128,ls,null);for(int i=0;i<ls.Count;i++){var x=ls[i];bool exclude=_excludeByBuffKey&&x.ContainsBuff(_excludeBuffKey);bool same=_excludeTarget&&t!=null&&x==t;if(exclude||same)continue;var bb=new Blackboard(blackboard);var b=x.AddBuff(_buffData,s,snapshot.buff.ability,bb,null,null,null);if(_isDerivedBuff)Buff.AddDerivedBuffSafe(snapshot.buff,b,_finishDerivedBuffIfParentFinish);if(_onlyToFirstTarget)break;}return true; }
        [Rva(0x10fb310)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fb310); }
        [Rva(0x10fb3b0)] public CreateBuffToToken() { throw new NoImpl(0x10fb3b0); }
    }
}
