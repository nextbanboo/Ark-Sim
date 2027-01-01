using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignGameCityScoreToBB : ActionNode
    {
        public string _outputKey;

        public override SourceType allowedSource
        {
            [Rva(0x117f6d0)] get { return SourceType.ALL; }
        }
        [Rva(0x117f4e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117f4e0); }
        [Rva(0x117f640)] public AssignGameCityScoreToBB() { throw new NoImpl(0x117f640); }
    }
}
