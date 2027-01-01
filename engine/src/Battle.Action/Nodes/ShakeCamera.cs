using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ShakeCamera : ActionNode
    {
        public float _duration;
        public Vector3 _strength;
        public int _vibrato;
        public float _randomness;
        public bool _allowNoSource;

        public override SourceType allowedSource
        {
            [Rva(0x1266d00)] get { return SourceType.ALL; }
        }
        [Rva(0x1266b30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1266b30); }
        [Rva(0x1266c60)] public ShakeCamera() { throw new NoImpl(0x1266c60); }
    }
}
