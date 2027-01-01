using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateTileBindingGlobalBuff : ActionNode
    {
        public ActionTargetType _abilitySource;
        public ActionTargetType _selectorTarget;
        public string _abilityName;
        public string _globalBuffPrefabKey;
        public string _globalBuffKey;

        public override SourceType allowedSource
        {
            [Rva(0x11b2720)] get { return SourceType.ALL; }
        }
        [Rva(0x11b2260)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b2260); }
        [Rva(0x11b2690)] public CreateTileBindingGlobalBuff() { throw new NoImpl(0x11b2690); }
    }
}
