using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsSummonerAlive : ActionNode
    {
        public ActionTargetType _token;

        public override SourceType allowedSource
        {
            [Rva(0x1201680)] get { return SourceType.ALL; }
        }
        [Rva(0x1201330)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1201330); }
        [Rva(0x1201620)] public IsSummonerAlive() { throw new NoImpl(0x1201620); }
    }
}
