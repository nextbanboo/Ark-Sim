using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MarkFogView : ActionNode
    {
        public string _envSystemKey;
        public bool _globalRange;
        public string _rangeId;
        public ActionTargetType _targetType;
        public bool _markInView;
        public bool _markOldTilePos;

        public override SourceType allowedSource
        {
            [Rva(0x12754d0)] get { return SourceType.ALL; }
        }
        public bool useRangeId
        {
            [Rva(0x1275530)] get { return _globalRange == false; }
        }
        [Rva(0x1275160)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1275160); }
        [Rva(0x1275460)] public MarkFogView() { throw new NoImpl(0x1275460); }
    }
}
