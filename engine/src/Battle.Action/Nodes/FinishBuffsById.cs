using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishBuffsById : ActionNode
    {
        public string _buffKey;
        public bool _loadFromBlackboard;
        public bool _decCntIfStack;
        public bool _updateOverrideMap;
        public ActionTargetType _targetType;
        public bool _checkBuffSource;
        public ActionTargetType _sourceType;
        public bool _alsoClearNullSource;
        public bool _finishHostBuff;
        public bool _excludeThisBuff;
        public string _decCntKey;
        public int _decCnt;

        public override SourceType allowedSource
        {
            [Rva(0x10ff980)] get { return SourceType.ALL; }
        }
        public bool decCntIfStack
        {
            [Rva(0x10ffa40)] get { return _decCntIfStack; }
        }
        public bool checkBuffSource
        {
            [Rva(0x10ff9e0)] get { return _checkBuffSource; }
        }
        [Rva(0x10ff690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType);var k=_loadFromBlackboard?blackboard.GetStringOrDefault("buff_key",_buffKey,true):_buffKey;if(x==null)return true;if(_finishHostBuff){var u=x as Unit;if(u==null)return false;x=u.FetchHost();if(x==null)return false;}if(!_checkBuffSource){int n=blackboard.GetIntOrDefault(_decCntKey,_decCnt,false);x.RemoveBuffs(k,_decCntIfStack,_updateOverrideMap,n,_excludeThisBuff?snapshot.buff:null);}else{var s=GetActionTarget(ref snapshot,_sourceType);if(s!=null)x.RemoveBuffsByBuffSource(s,k,_alsoClearNullSource);}return true; }
        [Rva(0x10ff900)] public FinishBuffsById() { throw new NoImpl(0x10ff900); }
    }
}
