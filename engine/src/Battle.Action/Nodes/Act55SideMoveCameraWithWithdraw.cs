using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act55SideMoveCameraWithWithdraw : ActionNode, IEffectSource
    {
        public bool _loadOffsetFromBlackboard;
        public Vector3 _offset;
        public string _offsetKey;
        public float _delay;
        public string _cameraEffectKey;

        public override SourceType allowedSource
        {
            [Rva(0x10c72a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10c7120)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x10c7120); }
        [Rva(0x10c6f10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c6f10); }
        [Rva(0x10c71c0)] public Act55SideMoveCameraWithWithdraw() { throw new NoImpl(0x10c71c0); }
    }
}
