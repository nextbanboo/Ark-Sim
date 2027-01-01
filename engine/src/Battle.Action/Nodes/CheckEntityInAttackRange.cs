using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEntityInAttackRange : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _useSourceHost;
        public bool _useOverlap;

        public override SourceType allowedSource
        {
            [Rva(0x1210dd0)] get { return SourceType.ALL; }
        }
        [Rva(0x1210750)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_sourceType) as Unit;var t=GetActionTarget(ref snapshot,_targetType);if(u==null || t==null)return false;if(_useSourceHost){var c=u as Character;if(c==null || !c.isToken)return false;u=c.FetchHost() as Unit;if(u==null)return false;}
            var s=u.GetCurrentModeSelector();if(s==null)return false;if(!_useOverlap)return s.CheckTargetIn(t);var r=s as RangeSelector;if(r==null || r.range==null)return false;
            using(var list=r.range.FindTargets_DISPOSE(u.mapPosition,r.targetOptions,e=>u.mapLayer==e.mapLayer)){for(int i=0;i<list.Count;i++)if(list[i].instanceUid==t.instanceUid)return true;return false;} }
        [Rva(0x1210d60)] public CheckEntityInAttackRange() { throw new NoImpl(0x1210d60); }
    }
}
