using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonRandomEnemyWithRuntimeRoute : ActionNode
    {
        public string[] _randomEnemys;
        public bool _noSource;
        public ActionTargetType _source;
        public MotionMode _motionMode;
        public bool _unharmful;
        public bool _alwaysCountAsKilled;
        public float _waitTime;
        public float _offset;

        public override SourceType allowedSource
        {
            [Rva(0x11edff0)] get { return SourceType.ALL; }
        }
        [Rva(0x11edc40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11edc40); }
        [Rva(0x11edf80)] public SummonRandomEnemyWithRuntimeRoute() { throw new NoImpl(0x11edf80); }
    }
}
