using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideOnFireSeedKilledOutside : ActionNode
    {
        public ActionTargetType _fireSeedType;
        public ActionTargetType _killerType;
        public string _spGainKeyKilledOutside;
        public int _defaultSpGainKilledOutside;

        public override SourceType allowedSource
        {
            [Rva(0x10c15f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10c12c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c12c0); }
        [Rva(0x10c1550)] public Act52SideOnFireSeedKilledOutside() { throw new NoImpl(0x10c1550); }
    }
}
