using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Kalts2S3ApplyExtraBuildableChecker : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x12603d0)] get { return SourceType.ALL; }
        }
        [Rva(0x1260100)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1260100); }
        [Rva(0x1260360)] public Kalts2S3ApplyExtraBuildableChecker() { throw new NoImpl(0x1260360); }
    }
}
