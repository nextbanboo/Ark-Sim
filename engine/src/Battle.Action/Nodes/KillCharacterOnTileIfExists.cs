using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class KillCharacterOnTileIfExists : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _noSource;
        public bool _skipReborn;
        public bool _skipClearCharacterIfExists;
        public bool _useProjectileTraceMapPos;

        public override SourceType allowedSource
        {
            [Rva(0x1261250)] get { return SourceType.ALL; }
        }
        [Rva(0x1260e70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1260e70); }
        [Rva(0x12611f0)] public KillCharacterOnTileIfExists() { throw new NoImpl(0x12611f0); }
    }
}
