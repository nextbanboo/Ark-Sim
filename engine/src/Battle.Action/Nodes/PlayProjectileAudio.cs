using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class PlayProjectileAudio : ActionNode, IAudioSource
    {
        public string _audioSignal;

        public override SourceType allowedSource
        {
            [Rva(0x1263940)] get { return SourceType.FROM_PROJECTILE; }
        }
        [Rva(0x12636d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(string.IsNullOrEmpty(_audioSignal)||snapshot.projectile==null)return false;BattleController.PlayAudioAtPos("ON_CUSTOM_TRIGGER",_audioSignal,snapshot.projectile.worldPosition,null);return true; }
        [Rva(0x1263840)] public void GatherAudio(List<string> results) { throw new NoImpl(0x1263840); }
        [Rva(0x12638e0)] public PlayProjectileAudio() { throw new NoImpl(0x12638e0); }
    }
}
