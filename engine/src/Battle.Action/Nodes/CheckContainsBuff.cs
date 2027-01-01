using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckContainsBuff : ActionNode
    {
        public ActionTargetType _targetType;
        public string[] _buffKeys;
        public bool isAND;
        public bool _loadFromBlackboard;
        public bool _checkBuffSource;
        public ActionTargetType _buffSourceType;
        public bool _checkSourceHost;
        public bool m_result;

        public override SourceType allowedSource
        {
            [Rva(0x120b190)] get { return SourceType.ALL; }
        }
        public bool checkBuffSource
        {
            [Rva(0x120b1f0)] get { return _checkBuffSource; }
        }
        [Rva(0x120ad10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var target=GetActionTarget(ref snapshot,_targetType);if(target==null||(_buffKeys==null||_buffKeys.Length==0)&&!_loadFromBlackboard)return false;var s=GetActionTarget(ref snapshot,_buffSourceType);if(_loadFromBlackboard){m_result=false;var k=blackboard.GetStringOrDefault("buff_key",null,true);if(!string.IsNullOrEmpty(k))m_result=_CheckContainsBuffInternal(k,target,s);}else{bool all=isAND;m_result=all;int n=_buffKeys?.Length??0;for(int i=0;i<n;i++){bool prev=m_result;bool r=_CheckContainsBuffInternal(_buffKeys[i],target,s);m_result=all?r&prev:r||prev;}}return m_result; }
        [Rva(0x120afc0)] public bool _CheckContainsBuffInternal(string buffKey, Entity target, Entity source) { if(!_checkBuffSource)return target.ContainsBuff(buffKey);if(_checkSourceHost){var u=source as Unit;if(u==null)return false;source=u.FetchHost();if(source==null)return false;}return target.ContainsBuffFromCertainSource(buffKey,source); }
        [Rva(0x120b120)] public CheckContainsBuff() { throw new NoImpl(0x120b120); }
    }
}
