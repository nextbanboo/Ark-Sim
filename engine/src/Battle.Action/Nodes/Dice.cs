using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Dice : ActionNode
    {
        public string _probKey;

        public override SourceType allowedSource
        {
            [Rva(0x11b34a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11b32f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var p=blackboard.GetFpOrDefault(_probKey,(FP)0,true);return BattleController.randomImp.Dice(p); }
        [Rva(0x11b3410)] public Dice() { throw new NoImpl(0x11b3410); }
    }
}
