using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckSourceInHitRange : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _includeSourceContext;
        public ActionTargetType _sourceType;
        public ActionPurposeMask _purposeMask;

        public override SourceType allowedSource
        {
            [Rva(0x1215000)] get { return SourceType.ALL; }
        }
        [Rva(0x1214ca0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType);if(e==null)return true;var o=new Entity.HitRangeOption{pos=GridPosition.FromVectorPosition(GetActionSourcePos(ref snapshot))};if(_includeSourceContext){var s=GetActionTarget(ref snapshot,_sourceType);o.sourceEntity=s;o.sourceSide=s!=null?s.side:snapshot.projectile!=null?snapshot.projectile.side:default;o.purposeMask=_purposeMask;}return e.IsInHitRange(o); }
        [Rva(0x1214f90)] public CheckSourceInHitRange() { throw new NoImpl(0x1214f90); }
    }
}
