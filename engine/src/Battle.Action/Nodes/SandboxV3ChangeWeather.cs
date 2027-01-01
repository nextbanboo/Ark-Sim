using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3ChangeWeather : ActionNode
    {
        public string _weatherKey;
        public bool _enable;

        public override SourceType allowedSource
        {
            [Rva(0x11e1ef0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e1d80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e1d80); }
        [Rva(0x11e1e90)] public SandboxV3ChangeWeather() { throw new NoImpl(0x11e1e90); }
    }
}
