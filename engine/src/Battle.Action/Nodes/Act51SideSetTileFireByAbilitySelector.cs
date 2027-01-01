using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act51SideSetTileFireByAbilitySelector : ActionNode
    {
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _isFire;

        public override SourceType allowedSource
        {
            [Rva(0x10c03a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10bfee0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bfee0); }
        [Rva(0x10c0330)] public Act51SideSetTileFireByAbilitySelector() { throw new NoImpl(0x10c0330); }
    }
}
