using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideKillTrapOnTileIfExists : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _noSource;
        public bool _skipReborn;
        public string _trapId;

        public override SourceType allowedSource
        {
            [Rva(0x10bdf40)] get { return SourceType.ALL; }
        }
        [Rva(0x10bdb40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bdb40); }
        [Rva(0x10bdeb0)] public Act49sideKillTrapOnTileIfExists() { throw new NoImpl(0x10bdeb0); }
    }
}
