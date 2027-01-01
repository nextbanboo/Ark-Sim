using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act44SideEndRushTimeByBoss : ActionNode
    {
        public string _envSysKey;

        public override SourceType allowedSource
        {
            [Rva(0x10b3600)] get { return SourceType.ALL; }
        }
        [Rva(0x10b3430)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b3430); }
        [Rva(0x10b3570)] public Act44SideEndRushTimeByBoss() { throw new NoImpl(0x10b3570); }
    }
}
