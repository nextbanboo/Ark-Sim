using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Mainline17MoveCameraWithWithdraw : ActionNode
    {
        public bool _loadOffsetFromBlackboard;
        public Vector3 _offset;
        public string _offsetKey;
        public float _delay;

        public override SourceType allowedSource
        {
            [Rva(0x1261900)] get { return SourceType.ALL; }
        }
        [Rva(0x1261630)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1261630); }
        [Rva(0x1261840)] public Mainline17MoveCameraWithWithdraw() { throw new NoImpl(0x1261840); }
    }
}
