using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act29SideCheckCurrentAudioType : ActionNode
    {
        public string _evnSysKey;
        public Act29SideManager.AudioType _audioType;

        public override SourceType allowedSource
        {
            [Rva(0x12523a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1252180)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1252180); }
        [Rva(0x1252310)] public Act29SideCheckCurrentAudioType() { throw new NoImpl(0x1252310); }
    }
}
