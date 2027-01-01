using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCertainSideContainsBuffUnitsCntToBlackboard : ActionNode
    {
        public SideType _sideMask;
        public bool _filterProfessionMask;
        public string _buffKey;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e0710)] get { return SourceType.ALL; }
        }
        [Rva(0x10e03b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e03b0); }
        [Rva(0x10e06b0)] public AssignCertainSideContainsBuffUnitsCntToBlackboard() { throw new NoImpl(0x10e06b0); }
    }
}
