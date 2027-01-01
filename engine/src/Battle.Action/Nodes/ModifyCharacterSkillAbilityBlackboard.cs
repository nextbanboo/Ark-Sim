using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyCharacterSkillAbilityBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _updateSkillAbilitySelector;

        public override SourceType allowedSource
        {
            [Rva(0x122ebc0)] get { return SourceType.ALL; }
        }
        [Rva(0x122e950)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122e950); }
        [Rva(0x122eb60)] public ModifyCharacterSkillAbilityBlackboard() { throw new NoImpl(0x122eb60); }
    }
}
