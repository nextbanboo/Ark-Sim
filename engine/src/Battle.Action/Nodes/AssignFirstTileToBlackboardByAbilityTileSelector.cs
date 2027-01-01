using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignFirstTileToBlackboardByAbilityTileSelector : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public bool _useFirstActiveAbility;
        public string _colKey;
        public string _rowKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e4530)] get { return SourceType.ALL; }
        }
        [Rva(0x10e4120)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e4120); }
        [Rva(0x10e4470)] public AssignFirstTileToBlackboardByAbilityTileSelector() { throw new NoImpl(0x10e4470); }
    }
}
