using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterId : ActionNode
    {
        public ActionTargetType _targetType;
        public string _filterId;
        public string _filterIdKey;
        public List<string> _filterIds;
        public bool _isUnset;

        public override SourceType allowedSource
        {
            [Rva(0x1217f50)] get { return SourceType.ALL; }
        }
        [Rva(0x1217d10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=GetActionTarget(ref snapshot,_targetType);if(t==null)return false;var id=blackboard.GetStringOrDefault(_filterIdKey,_filterId,false);bool r=_isUnset?t.id!=id:string.Equals(t.id,id);if(!CollectionExtensions.IsNullOrEmpty(_filterIds)){bool has=CollectionExtensions.ContainsItem(_filterIds,t.id);r=_isUnset?r && !has:r || has;}return r; }
        [Rva(0x1217ec0)] public FilterId() { throw new NoImpl(0x1217ec0); }
    }
}
