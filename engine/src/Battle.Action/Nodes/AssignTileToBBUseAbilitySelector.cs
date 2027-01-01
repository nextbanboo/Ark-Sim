using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignTileToBBUseAbilitySelector : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x121e900)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x121e530)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121e530); }
        [Rva(0x121e870)] public AssignTileToBBUseAbilitySelector() { throw new NoImpl(0x121e870); }
    }
}
