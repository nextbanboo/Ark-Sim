using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffStacked : ActionNode, IBuffSource, ICreateBuffNode
    {
        public BuffData _buff;
        public ActionTargetType _buffOwner;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;
        public string _stackCntKey;
        public int _stackCnt;
        public bool _isDisableOverrideBuff;

        public override SourceType allowedSource
        {
            [Rva(0x10f7ef0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10f7a70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_buffOwner);if(x==null)return false;var bb=new Blackboard(blackboard);int cnt=blackboard.GetIntOrDefault(_stackCntKey,_stackCnt,false);if((int)_buff.overrideType==1 || _isDisableOverrideBuff && _buff.disableOverride){for(;cnt>0;--cnt)_AddBuff(x,ref snapshot,bb);}else _AddBuff(x,ref snapshot,bb);return true; }
        [Rva(0x10f7cc0)] public void _AddBuff(Entity buffOwner, ref Context.Snapshot snapshot, Blackboard blackboard) { var b=buffOwner.AddBuff(_buff,snapshot.buff.source,snapshot.buff.ability,blackboard,null,null,null);if(_isDerivedBuff)Buff.AddDerivedBuffSafe(snapshot.buff,b,_finishDerivedBuffIfParentFinish); }
        [Rva(0x10f7c30)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10f7c30); }
        [Rva(0x10f7e10)] public CreateBuffStacked() { throw new NoImpl(0x10f7e10); }
    }
}
