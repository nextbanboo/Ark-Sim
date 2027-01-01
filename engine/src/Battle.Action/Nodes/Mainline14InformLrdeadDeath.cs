using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Mainline14InformLrdeadDeath : ActionNode
    {
        public string _evnSysKey;

        public override SourceType allowedSource
        {
            [Rva(0x1273ec0)] get { return SourceType.ALL; }
        }
        [Rva(0x1273ca0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1273ca0); }
        [Rva(0x1273e30)] public Mainline14InformLrdeadDeath() { throw new NoImpl(0x1273e30); }
    }
}
