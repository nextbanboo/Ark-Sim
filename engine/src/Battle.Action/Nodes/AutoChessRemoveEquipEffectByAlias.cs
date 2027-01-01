using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessRemoveEquipEffectByAlias : ActionNode
    {
        public ActionTargetType _source;
        public string _aliasKey;
        public string _targetsKey;

        public override SourceType allowedSource
        {
            [Rva(0x10d5250)] get { return SourceType.ALL; }
        }
        [Rva(0x10d4d50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d4d50); }
        [Rva(0x10d51c0)] public AutoChessRemoveEquipEffectByAlias() { throw new NoImpl(0x10d51c0); }
    }
}
