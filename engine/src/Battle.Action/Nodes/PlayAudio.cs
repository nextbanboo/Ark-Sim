using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class PlayAudio : ActionNode, IAudioSource
    {
        public ActionTargetType _target;
        public string _audioSignal;

        public override SourceType allowedSource
        {
            [Rva(0x1263430)] get { return SourceType.ALL; }
        }
        [Rva(0x12631b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_target);if(x==null||string.IsNullOrEmpty(_audioSignal))return false;BattleController.PlayAudioAtPos("ON_CUSTOM_TRIGGER",_audioSignal,x.worldPosition,null);return true; }
        [Rva(0x1263330)] public void GatherAudio(List<string> results) { throw new NoImpl(0x1263330); }
        [Rva(0x12633d0)] public PlayAudio() { throw new NoImpl(0x12633d0); }
    }
}
