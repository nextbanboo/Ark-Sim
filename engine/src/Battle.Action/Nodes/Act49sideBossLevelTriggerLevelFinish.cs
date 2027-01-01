using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossLevelTriggerLevelFinish : ActionNode
    {
        public ActionTargetType _sourceType;
        public float _delayToKillAll;
        public float _delayToFinishLevel;

        public override SourceType allowedSource
        {
            [Rva(0x10ba740)] get { return SourceType.ALL; }
        }
        [Rva(0x10ba470)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ba470); }
        [Rva(0x10ba6c0)] public Act49sideBossLevelTriggerLevelFinish() { throw new NoImpl(0x10ba6c0); }
    }
}
