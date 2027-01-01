using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ReleaseEnemyFromCurrentWave : ActionNode
    {
        public bool _trackEnemyAtNextWave;
        public int _trackEnemyAtWaveDelta;
        public ActionTargetType _sourceType;
        public bool _trackEnemyAtSpecificWave;
        public bool _removeWaveCache;

        public override SourceType allowedSource
        {
            [Rva(0x1277ea0)] get { return SourceType.ALL; }
        }
        [Rva(0x1277ba0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1277ba0); }
        [Rva(0x1277e30)] public ReleaseEnemyFromCurrentWave() { throw new NoImpl(0x1277e30); }
    }
}
