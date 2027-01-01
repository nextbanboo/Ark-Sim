using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MarkFogViewByAbilitySelector : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;
        public bool _markInView;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x1275100)] get { return SourceType.ALL; }
        }
        [Rva(0x1274da0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1274da0); }
        [Rva(0x1275070)] public MarkFogViewByAbilitySelector() { throw new NoImpl(0x1275070); }
    }
}
