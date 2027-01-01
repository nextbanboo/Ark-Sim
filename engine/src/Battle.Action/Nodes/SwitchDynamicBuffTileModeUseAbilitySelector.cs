using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchDynamicBuffTileModeUseAbilitySelector : ActionNode, IAudioSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _abilityName;
        public Operation _operation;
        public int _modeIndex;
        public string _audioSignal;

        public override SourceType allowedSource
        {
            [Rva(0x12066c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1205f50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1205f50); }
        [Rva(0x1206570)] public void GatherAudio(List<string> results) { throw new NoImpl(0x1206570); }
        [Rva(0x1206610)] public SwitchDynamicBuffTileModeUseAbilitySelector() { throw new NoImpl(0x1206610); }

        public enum Operation
        {
            FLIP_BOOL = 0,
            INDEX = 1,
        }
    }
}
