using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TrackEnemyInLaterWave : ActionNode
    {
        public int _nextWaveStride;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1280160)] get { return SourceType.ALL; }
        }
        [Rva(0x127ff40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127ff40); }
        [Rva(0x12800f0)] public TrackEnemyInLaterWave() { throw new NoImpl(0x12800f0); }
    }
}
