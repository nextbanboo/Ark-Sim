using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act31SideAddAreaPollute : ActionNode
    {
        public ActionTargetType _sourceType;
        public bool _useSnapshotTile;
        public int _addPolluteV;
        public bool _needCheckTile;
        public float _rangeRadius;

        public override SourceType allowedSource
        {
            [Rva(0x10ac360)] get { return SourceType.ALL; }
        }
        [Rva(0x10abd90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10abd90); }
        [Rva(0x10ac2f0)] public Act31SideAddAreaPollute() { throw new NoImpl(0x10ac2f0); }
    }
}
