using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act29SideSwitchCurretnAudioType : ActionNode
    {
        public string _evnSysKey;
        public bool _switchToOposite;
        public string _typeKey;
        public bool _isFirstTime;
        public bool _isTriggeredByBoss;
        public bool _muteAudio;

        public override SourceType allowedSource
        {
            [Rva(0x1252760)] get { return SourceType.ALL; }
        }
        [Rva(0x1252400)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1252400); }
        [Rva(0x12526b0)] public Act29SideSwitchCurretnAudioType() { throw new NoImpl(0x12526b0); }
    }
}
