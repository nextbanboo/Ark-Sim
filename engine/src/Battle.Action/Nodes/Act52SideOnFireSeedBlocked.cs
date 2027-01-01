using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideOnFireSeedBlocked : ActionNode
    {
        public ActionTargetType _fireSeedType;
        public string _spGainKey;
        public int _defaultSpGain;

        public override SourceType allowedSource
        {
            [Rva(0x10c5550)] get { return SourceType.ALL; }
        }
        [Rva(0x10c5210)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c5210); }
        [Rva(0x10c54b0)] public Act52SideOnFireSeedBlocked() { throw new NoImpl(0x10c54b0); }
    }
}
