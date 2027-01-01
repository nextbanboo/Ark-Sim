using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act31SideAssignAreaPolluteValueToBB : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _polluteVKey;
        public bool _assignPVRatio;
        public bool _assignTilePV;

        public override SourceType allowedSource
        {
            [Rva(0x10ac6f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ac3c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ac3c0); }
        [Rva(0x10ac660)] public Act31SideAssignAreaPolluteValueToBB() { throw new NoImpl(0x10ac660); }
    }
}
