using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GainToken : ActionNode, IEffectSource, IAudioSource
    {
        public Deck.Card.RechargeTiming _rechargeTiming;
        public bool _getPlayerSideFromActionTargetType;
        public ActionTargetType _targetType;
        public bool _spiltTokenKey;
        public string[] _effectKeys;
        public string _extraLogKey;
        public string _extraAudioKey;

        public override SourceType allowedSource
        {
            [Rva(0x12005a0)] get { return SourceType.ALL; }
        }
        [Rva(0x12001e0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x12001e0); }
        [Rva(0x11ffc20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ffc20); }
        [Rva(0x1200290)] public void _GainToken(PlayerSide playerSide, string key, int count) { throw new NoImpl(0x1200290); }
        [Rva(0x1200140)] public void GatherAudio(List<string> results) { throw new NoImpl(0x1200140); }
        [Rva(0x1200530)] public GainToken() { throw new NoImpl(0x1200530); }
    }
}
