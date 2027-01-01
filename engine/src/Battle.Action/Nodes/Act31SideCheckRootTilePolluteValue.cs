using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act31SideCheckRootTilePolluteValue : ActionNode
    {
        public ActionTargetType _sourceType;
        public CompareType _condType;
        public string _checkValueKey;
        public int _checkValue;
        public bool _checkSourceBehindTile;
        public bool _needAreaPV;

        public override SourceType allowedSource
        {
            [Rva(0x10ad0a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10acd00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10acd00); }
        [Rva(0x10ad010)] public Act31SideCheckRootTilePolluteValue() { throw new NoImpl(0x10ad010); }
    }
}
