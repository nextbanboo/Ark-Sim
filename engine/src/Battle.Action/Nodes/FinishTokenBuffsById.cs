using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishTokenBuffsById : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _buffKey;
        public bool _loadFromBlackboard;
        public bool _decCntIfStack;
        public bool _updateOverrideMap;

        public override SourceType allowedSource
        {
            [Rva(0x11143e0)] get { return SourceType.ALL; }
        }
        [Rva(0x1114010)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_sourceType) as Character;if(c==null)return false;var k=_loadFromBlackboard?blackboard.GetStringOrDefault("buff_key",_buffKey,true):_buffKey;using var ls=BattleController.AllocateEntityList_DISPOSE();c.FetchTokenOrHost(128,ls,null);for(int i=0;i<ls.Count;i++){var x=ls[i];if(x!=null)x.RemoveBuffs(k,_decCntIfStack,_updateOverrideMap,1,null);}ls.Clear();return true; }
        [Rva(0x1114370)] public FinishTokenBuffsById() { throw new NoImpl(0x1114370); }
    }
}
