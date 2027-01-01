using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RestartAuraAbilityBySideType : ActionNode
    {
        public ActionTargetType _target;
        public SideType _sideType;
        public bool _dealWithAuraAbility;
        public bool _dealWithGlobalAuraAbility;
        public bool _dealWithNonPhysicsAuraAbility;
        public static List<Ability> s_cachedAbilities;

        public override SourceType allowedSource
        {
            [Rva(0x1230010)] get { return SourceType.ALL; }
        }
        [Rva(0x122fa40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122fa40); }
        [Rva(0x122ff80)] public RestartAuraAbilityBySideType() { throw new NoImpl(0x122ff80); }
        static RestartAuraAbilityBySideType() { } // .cctor 0x122fef0: static data is imported from original memory
    }
}
