using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerTokenSkillWithinManhattanDistance : ActionNode
    {
        public ActionTargetType _hostType;

        public override SourceType allowedSource
        {
            [Rva(0x11f0f90)] get { return SourceType.ALL; }
        }
        [Rva(0x11f0b10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var host = GetActionTarget(ref snapshot, _hostType) as Character;
        if (host == null) return false;
        using (GenericListPool<Entity>.Get(out var tokens))
        {
            var dist = blackboard.GetFpOrDefault("dist", (FP)0f, true);
            host.FetchTokenOrHost(128, tokens, null);
            for (int i = 0; i < tokens.Count; i++)
            {
                var token = tokens[i] as Character;
                if (token != null && MathUtil.LE((FP)(token.gridPosition - host.gridPosition).manhattan, dist)) token.RemoteTrigSkill();
            }
        }
        return true;
    }
        [Rva(0x11f0f20)] public TriggerTokenSkillWithinManhattanDistance() { throw new NoImpl(0x11f0f20); }
    }
}
