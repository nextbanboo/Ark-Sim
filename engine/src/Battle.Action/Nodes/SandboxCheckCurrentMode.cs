using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxCheckCurrentMode : ActionNode
    {
        public bool _checkBuildMode;
        public bool _checkNodeType;
        public SandboxV2NodeType _sandboxNodeTypeV2;
        public bool _checkSeasonType;
        public SandboxV2SeasonType _sandboxSeasonTypeV2;
        public bool _checkWeatherType;
        public string _sandboxWeatherType;

        public override SourceType allowedSource
        {
            [Rva(0x11d0350)] get { return SourceType.ALL; }
        }
        [Rva(0x11d0190)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d0190); }
        [Rva(0x11d02e0)] public SandboxCheckCurrentMode() { throw new NoImpl(0x11d02e0); }
    }
}
