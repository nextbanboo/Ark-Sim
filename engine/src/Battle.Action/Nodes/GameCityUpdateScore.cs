using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GameCityUpdateScore : ActionNode
    {
        public ActionTargetType _targetType;
        public string _multiplierBuffKey;
        public string _scaleKey;
        public ActionTargetType _multiplierTargetType;

        public override SourceType allowedSource
        {
            [Rva(0x1188d70)] get { return SourceType.ALL; }
        }
        [Rva(0x1188840)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1188840); }
        [Rva(0x1188aa0)] public int _ResolveScoreValue(Blackboard blackboard, ref Context.Snapshot snapshot) { throw new NoImpl(0x1188aa0); }
        [Rva(0x1188cb0)] public GameCityUpdateScore() { throw new NoImpl(0x1188cb0); }
    }
}
