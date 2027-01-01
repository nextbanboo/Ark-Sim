using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBlockerContainsBuff : ActionNode
    {
        public ActionTargetType _targetType;
        public string[] _buffKeys;
        public bool _isAND;
        public bool _loadFromBlackboard;
        public bool _checkBuffSource;
        public ActionTargetType _buffSourceType;
        public bool m_result;

        public override SourceType allowedSource
        {
            [Rva(0x1208eb0)] get { return SourceType.ALL; }
        }
        public bool checkBuffSource
        {
            [Rva(0x1208f10)] get { return _checkBuffSource; }
        }
        [Rva(0x1208a20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType) as Enemy;if(e==null)return false;var target=e.blocker;if(target==null||(_buffKeys==null||_buffKeys.Length==0)&&!_loadFromBlackboard)return false;var source=GetActionTarget(ref snapshot,_buffSourceType);if(_loadFromBlackboard){m_result=false;var k=blackboard.GetStringOrDefault("buff_key",null,true);if(!string.IsNullOrEmpty(k))m_result=_CheckContainsBuffInternal(k,target,source);}else{bool all=_isAND;m_result=all;int n=_buffKeys?.Length??0;for(int i=0;i<n;i++){bool old=m_result;bool yes=_CheckContainsBuffInternal(_buffKeys[i],target,source);m_result=all?(yes&old):(yes||old);}}return m_result; }
        [Rva(0x1208d80)] public bool _CheckContainsBuffInternal(string buffKey, Entity target, Entity source) { throw new NoImpl(0x1208d80); }
        [Rva(0x1208e40)] public CheckBlockerContainsBuff() { throw new NoImpl(0x1208e40); }
    }
}
