using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffById : ActionNode, IBuffSource
    {
        public string _buffKey;
        public ActionTargetType _buffOwner;
        public bool _isDerivedBuff;
        public bool _loadFromBlackboard;
        public bool _finishDerivedBuffIfParentFinish;
        public bool _failIfNotAdded;

        public override SourceType allowedSource
        {
            [Rva(0x10f4d90)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10f4a70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var k=_buffKey;if(_loadFromBlackboard)k=blackboard.GetStringOrDefault("buff_key",k,true);if(string.IsNullOrEmpty(k))return false;var o=GetActionTarget(ref snapshot,_buffOwner);if(o==null)return false;var b=o.AddBuffById(k,snapshot.buff.source,snapshot.buff.ability,blackboard);if(_isDerivedBuff)Buff.AddDerivedBuffSafe(snapshot.buff,b,_finishDerivedBuffIfParentFinish);return !_failIfNotAdded || b!=null&&!b.isFinished; }
        [Rva(0x10f4c60)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10f4c60); }
        [Rva(0x10f4d20)] public CreateBuffById() { throw new NoImpl(0x10f4d20); }
    }
}
