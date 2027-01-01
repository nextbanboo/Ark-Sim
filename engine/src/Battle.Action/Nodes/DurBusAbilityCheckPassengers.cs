using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DurBusAbilityCheckPassengers : ActionNode
    {
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _markCurrentPassengers;
        public bool _setSearchPassengersStatus;
        public bool _searchPassengersStatus;

        public override SourceType allowedSource
        {
            [Rva(0x122a700)] get { return SourceType.ALL; }
        }
        [Rva(0x122a3e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122a3e0); }
        [Rva(0x122a660)] public DurBusAbilityCheckPassengers() { throw new NoImpl(0x122a660); }
    }
}
