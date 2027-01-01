using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffs : ActionNode, IBuffSource
    {
        public BuffPair _buffPair;
        public ActionTargetType _buffOwner;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;
        public List<BuffData> m_buff;

        public override SourceType allowedSource
        {
            [Rva(0x10fea40)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10fe500)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_buffOwner);if(x==null)return false;m_buff.Clear();if(_buffPair.useBlackboard){int n=(int)blackboard.GetFpOrDefault("times",(FP)_buffPair.count,true);for(int i=0;i<_buffPair.peeling+n;i++)m_buff.Add(_buffPair.buff);}else{for(int i=0;i<_buffPair.peeling+_buffPair.count;i++)m_buff.Add(_buffPair.buff);}var bb=new Blackboard(blackboard);int count=m_buff?.Count??0;for(int i=0;i<count;i++){var b=x.AddBuff(m_buff[i],snapshot.buff.source,snapshot.buff.ability,bb,null,null,null);if(_isDerivedBuff)Buff.AddDerivedBuffSafe(snapshot.buff,b,_finishDerivedBuffIfParentFinish);}m_buff.Clear();return true; }
        [Rva(0x10fe8e0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fe8e0); }
        [Rva(0x10fe980)] public CreateBuffs() { throw new NoImpl(0x10fe980); }

        public partial class BuffPair
        {
            public BuffData buff;
            public bool useBlackboard;
            public int count;
            public int peeling;

            [Rva(0x52acc0)] public BuffPair() { }
        }
    }
}
