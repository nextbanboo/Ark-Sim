using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerAbilityMergeBB : ActionNode
    {
        public ActionTargetType _ownerType;
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _checkCanUseAblityFlag;
        public bool _castDirectly;
        public bool _resetSelector;
        public List<string> _assignBBKeys;
        public bool _useFirstActiveAbility;
        public bool _useOwnerHost;
        public bool _useCastResult;
        public bool _excludeTarget;
        public ActionTargetType _excludeTargetType;

        public override SourceType allowedSource
        {
            [Rva(0x1231020)] get { return SourceType.ALL; }
        }
        [Rva(0x12307f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_ownerType) as Unit;if(u==null || _checkCanUseAblityFlag && !u.canUseAtkOrCbt)return false;var target=GetActionTarget(ref snapshot,_targetType);var name=blackboard.GetStringOrDefault("ability_name",_abilityName,false);if(string.IsNullOrEmpty(name))return false;
            if(_useOwnerHost){var c=u as Character;if(c==null)return false;u=c.FetchHost() as Unit;if(u==null)return false;}if(!u.TryFindFirstAttachedAbility(name,out var a,_useFirstActiveAbility))return false;
            if(CollectionExtensions.SafeCount(_assignBBKeys)!=0){foreach(var k in _assignBBKeys)if(blackboard.TryGetInternalData(k,out var d)){if(d.isNumericValue)a.blackboard.Assign(k,d.value);else a.blackboard.Assign(k,d.valueStr);}}else a.blackboard.Assign(blackboard);if(_resetSelector && a.selector!=null)a.selector.Reset(a.owner,a,null);bool r;
            if(_castDirectly)r=a.CastDirectly(null,true);else if(!_excludeTarget)r=a.CastToTarget(target,null,true);else{var ex=a.selector as IExcludeTarget;if(ex==null){DLog.LogError("selector won't exclude target");return false;}var t=GetActionTarget(ref snapshot,_excludeTargetType);if(t!=null)ex.AddExcludeTarget(t);try{r=a.CastToTarget(target,null,true);}finally{ex.ClearExcludeTarget();}}return !_useCastResult || r; }
        [Rva(0x1230f30)] public TriggerAbilityMergeBB() { throw new NoImpl(0x1230f30); }
    }
}
