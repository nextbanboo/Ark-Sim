using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfContainsTargetsInAttackRange : ActionNode
    {
        public ActionTargetType _sourceType;
        public TargetOptions _targetOptions;

        public override SourceType allowedSource
        {
            [Rva(0x1100d70)] get { return SourceType.ALL; }
        }
        [Rva(0x1100770)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var closure = new __c__DisplayClass4_0 { source = GetActionTarget(ref snapshot, _sourceType) as Unit };
        var source = closure.source;
        if (source == null || source.attack == null) return false;
        string id = source.attack.rangeId;
        if (string.IsNullOrEmpty(id)) return false;
        var options = _targetOptions;
        options.Init(source.side, source.playerSide, source);
        using var found = LitePhysicsUtil.FindTargetsInBox_DISPOSE(id, source.gridPosition, source.direction, options, new Func<Entity,bool>(closure._Execute_b__0));
        return CollectionExtensions.SafeCount(found) > 0;
    }
        [Rva(0x1100d00)] public IfContainsTargetsInAttackRange() { throw new NoImpl(0x1100d00); }
    }
}
