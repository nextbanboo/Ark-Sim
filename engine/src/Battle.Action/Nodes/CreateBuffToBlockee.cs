using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToBlockee : ActionNode, IBuffSource, ICreateBuffNode
    {
        public BuffData _buff;
        public ActionTargetType _buffOwner;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;
        public bool _considerEnemyAsBlocker;

        public override SourceType allowedSource
        {
            [Rva(0x10f8c10)] get { return SourceType.ALL; }
        }
        [Rva(0x10f84b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var s=GetActionTarget(ref snapshot,_buffOwner);if(s==null)return false;using var ls=BattleController.AllocateEntityList_DISPOSE();if(s is Enemy e){if(e.blocker!=null)ls.Add(e.blocker);if(_considerEnemyAsBlocker){for(int i=0;i<(e.blockedEnemies?.Count??0);i++)ls.Add(e.blockedEnemies[i]);}}else if(s is Character c){for(int i=0;i<(c.blockedEnemies?.Count??0);i++)ls.Add(c.blockedEnemies[i]);}if(ls.Count==0)return false;var bb=new Blackboard(blackboard);foreach(var x in ls){var b=x.AddBuff(_buff,s,snapshot.ability,bb,null,null,null);if(_isDerivedBuff)Buff.AddDerivedBuffSafe(snapshot.buff,b,_finishDerivedBuffIfParentFinish);}ls.Clear();return true; }
        [Rva(0x10f8ad0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10f8ad0); }
        [Rva(0x10f8b60)] public CreateBuffToBlockee() { throw new NoImpl(0x10f8b60); }
    }
}
