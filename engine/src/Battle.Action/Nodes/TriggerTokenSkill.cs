using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerTokenSkill : ActionNode
    {
        public ActionTargetType _hostType;
        public bool _isAutoSkill;

        public override SourceType allowedSource
        {
            [Rva(0x11f1380)] get { return SourceType.ALL; }
        }
        [Rva(0x11f0ff0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            var host = GetActionTarget(ref snapshot, _hostType) as Character;
            if (host == null) return false;
            using (var pooled = GenericListPool<Entity>.Get(out var tokens))
            {
                host.FetchTokenOrHost(128, tokens, null);
                for (int i = 0; i < tokens.Count; i++)
                {
                    var token = tokens[i] as Character;
                    if (_isAutoSkill) token.TriggerAutoSkill();
                    else token.RemoteTrigSkill();
                }
                tokens.Clear();
            }
            return true;
        }
        [Rva(0x11f1310)] public TriggerTokenSkill() { throw new NoImpl(0x11f1310); }
    }
}
