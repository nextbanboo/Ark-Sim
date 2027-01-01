using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTileInRange : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;
        public string[] _tileKeys;
        public bool _useCircle;
        public float _radius;

        public override SourceType allowedSource
        {
            [Rva(0x1227880)] get { return SourceType.ALL; }
        }
        [Rva(0x1227460)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1227460); }
        [Rva(0x12277e0)] public CheckTileInRange() { throw new NoImpl(0x12277e0); }
    }
}
