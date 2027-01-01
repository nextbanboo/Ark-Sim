using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DurBusAbilityForEachPassenger : ActionNode, IActionNodeSource
    {
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _setPassengerAsSource;
        public ActionNode[] _perPassengerNodes;

        public override SourceType allowedSource
        {
            [Rva(0x1183460)] get { return SourceType.ALL; }
        }
        public ActionNode[] PerPassengerNodes
        {
            [Rva(0x1183400)] get { return _perPassengerNodes; }
            [Rva(0x11834c0)] set { _perPassengerNodes = value; }
        }
        [Rva(0x1183050)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1183050); }
        [Rva(0x11832f0)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x11832f0); }
        [Rva(0x1183370)] public DurBusAbilityForEachPassenger() { throw new NoImpl(0x1183370); }
    }
}
