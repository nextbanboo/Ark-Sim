using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act44SideIsInRushTime : ActionNode
    {
        public string _envSysKey;

        public override SourceType allowedSource
        {
            [Rva(0x10b42b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b40e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b40e0); }
        [Rva(0x10b4220)] public Act44SideIsInRushTime() { throw new NoImpl(0x10b4220); }
    }
}
