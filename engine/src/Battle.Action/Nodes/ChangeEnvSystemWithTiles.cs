using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ChangeEnvSystemWithTiles : ActionNode
    {
        public string _envKey;
        public ActionTargetType _abilitySource;
        public ActionTargetType _selectorTarget;
        public string _abilityName;
        public bool _tryRuntimeLoad;
        public bool _useBlackboardForEnvSystem;
        public string _statusEvent;

        public bool tryRuntimeLoad
        {
            [Rva(0x12821e0)] get { return _tryRuntimeLoad; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1282180)] get { return SourceType.ALL; }
        }
        [Rva(0x1281df0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1281df0); }
        [Rva(0x1282120)] public ChangeEnvSystemWithTiles() { throw new NoImpl(0x1282120); }
    }
}
