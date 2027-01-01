using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RemoveGlobalBlackboard : ActionNode
    {
        public string _blackboardKey;
        public BattleGlobalBlackboard.BlackboardChannel _channel;

        public override SourceType allowedSource
        {
            [Rva(0x11655a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1165440)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1165440); }
        [Rva(0x1165530)] public RemoveGlobalBlackboard() { throw new NoImpl(0x1165530); }
    }
}
