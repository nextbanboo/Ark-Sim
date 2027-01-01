using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetTakeDamageMoveBackEnemyParam : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _damageThresholdKey;
        public string _moveStepKey;
        public string _maxOffsetPerSecondKey;

        public override SourceType allowedSource
        {
            [Rva(0x127c8f0)] get { return SourceType.ALL; }
        }
        [Rva(0x127c660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127c660); }
        [Rva(0x127c880)] public SetTakeDamageMoveBackEnemyParam() { throw new NoImpl(0x127c880); }
    }
}
