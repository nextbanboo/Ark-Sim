using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAbilityBlackboardFromOthers : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _sourceAbilityName;
        public bool _useSourceHost;
        public List<string> _sourceBBKeys;
        public ActionTargetType _targetType;
        public string _targetAbilityName;
        public bool _useSnapshotAbilityAsTarget;
        public List<string> _targetBBKeys;

        public override SourceType allowedSource
        {
            [Rva(0x121e0a0)] get { return SourceType.ALL; }
        }
        public bool useSnapshotAbilityAsTarget
        {
            [Rva(0x121e100)] get { return _useSnapshotAbilityAsTarget; }
        }
        [Rva(0x121da70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var src=GetActionTarget(ref snapshot,_sourceType) as Unit;if(src==null || string.IsNullOrEmpty(_sourceAbilityName))return false;if(_useSourceHost){src=src.FetchHost() as Unit;if(src==null)return false;}
            var target=GetActionTarget(ref snapshot,_targetType) as Unit;if(!_useSnapshotAbilityAsTarget && (target==null || string.IsNullOrEmpty(_targetAbilityName)))return false;
            if(!src.TryFindFirstAttachedAbility(_sourceAbilityName,out var a,false) || a==null || a.blackboard==null)return false;Ability b;if(_useSnapshotAbilityAsTarget)b=snapshot.ability;else if(!target.TryFindFirstAttachedAbility(_targetAbilityName,out b,false))return false;
            if(b==null || b.blackboard==null)return false;if(CollectionExtensions.IsNullOrEmpty(_sourceBBKeys) || CollectionExtensions.IsNullOrEmpty(_targetBBKeys)){b.blackboard.Assign(a.blackboard);return true;}Blackboard from=a.blackboard,to=b.blackboard;
            for(int i=0,n=CollectionExtensions.SafeCount(_targetBBKeys);i<n;i++){string k=_targetBBKeys[i],s=CollectionExtensions.SafeClampGet(_sourceBBKeys,i,null);if(string.IsNullOrEmpty(k) || string.IsNullOrEmpty(s) || !from.TryGetInternalData(s,out var d))continue;if(d.isStringValue)to.Assign(k,d.valueStr);else to.Assign(k,d.value);}return true; }
        [Rva(0x121df60)] public AssignAbilityBlackboardFromOthers() { throw new NoImpl(0x121df60); }
    }
}
