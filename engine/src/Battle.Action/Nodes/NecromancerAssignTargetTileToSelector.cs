using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class NecromancerAssignTargetTileToSelector : ActionNode
    {
        public ActionTargetType _tileTargetType;
        public ActionTargetType _selectorOwnerType;
        public string _abilityName;
        public bool _useFirstActiveAbility;
        public bool _ignoreRangeCheck;

        public override SourceType allowedSource
        {
            [Rva(0x128a840)] get { return SourceType.ALL; }
        }
        [Rva(0x128a550)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128a550); }
        [Rva(0x128a7b0)] public NecromancerAssignTargetTileToSelector() { throw new NoImpl(0x128a7b0); }
    }
}
