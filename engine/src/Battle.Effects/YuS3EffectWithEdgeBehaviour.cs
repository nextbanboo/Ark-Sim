using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class YuS3EffectWithEdgeBehaviour : Effect.Behaviour, IEffectSource, IHookEffectBehaviour
{
    public string _effectVerticalWhenAtWorldRight;
    public string _effectVerticalWhenAtWorldLeft;
    public string _effectWhenHorizontal;
    public string _effectEdgeWhenHorizontalLeft;
    public string _effectEdgeWhenHorizontalRight;
    public string _effectEdgeWhenVerticalWorldLeftUp;
    public string _effectEdgeWhenVerticalWorldLeftDown;
    public string _effectEdgeWhenVerticalWorldRightUp;
    public string _effectEdgeWhenVerticalWorldRightDown;
    public float _edgeEffectInterval;
    public float _edgeEffectIntervalFirstTick;
    public float _offset;
    public bool m_inited;
    public float m_lastEdgeEffectTime;
    public GridPosition m_playedPosition;
    public List<EffectPlayer> m_effectPlayers;

    [Rva(0x12d9db0)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12d9c10)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12d9e60)] [Visual] public void Update() { }
    [Rva(0x12d9a80)] [Visual] public void OnDestroy() { }
    [Rva(0x12da040)] [Visual] public void _InitPlayersIfNot() { }
    [Rva(0x12d9950)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0x12d9840)] [Visual] public void ChangeEffectsExt(string ext) { }
    [Rva(0x12da7e0)] [Visual] public string _ReplaceEffectName(string effectName, string ext) { return default; }
    [Rva(0x12da880)] [Visual] public YuS3EffectWithEdgeBehaviour() { }

    public abstract partial class EffectPlayer : IDisposable
    {
        public string m_effectKey;
        public ObjectPtr<Effect> m_effect;
        public ObjectPtr<Entity> m_owner;

        public SharedConsts.Direction ownerDir
        {
            [Rva(0x12c7620)] [Visual] get { return default; }
        }
        [Rva(0x12c72c0)] [Visual] public void OnInit(string effectKey, ObjectPtr<Entity> owner) { }
        [Rva(0x12c7110)] [Visual] public bool IsTileInvalid(GridPosition pos) { return default; }
        public abstract bool EffectNeedPlay();
        public abstract void OnEffectPlayed(ObjectPtr<Effect> eff);
        [Rva(0x12c7370)] [Visual] public void OnTick() { }
        [Rva(0x12c6fc0)] [Visual] public void Dispose() { }
        [Rva(0x12c75c0)] [Visual] public EffectPlayer() { }
    }

    public sealed partial class HorizontalEffectPlayer : EffectPlayer
    {
        public GridPosition m_posToCheck;
        public Vector3 m_effectPos;
        public GridPosition m_edgeOffset;

        [Rva(0x12c7ce0)] [Visual] public HorizontalEffectPlayer(GridPosition posToCheck, string effectKey, ObjectPtr<Entity> owner, Vector2 offset, GridPosition edgeOffset) { }
        [Rva(0x12c7a80)] [Visual] public override bool EffectNeedPlay() { return default; }
        [Rva(0x12c7c10)] [Visual] public override void OnEffectPlayed(ObjectPtr<Effect> eff) { }
        protected HorizontalEffectPlayer() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class VerticalEffectPlayer : EffectPlayer
    {
        public GridPosition m_posToCheck;
        public Vector3 m_effectPos;
        public bool m_playWhenRight;
        public GridPosition m_edgeOffset;

        [Rva(0x12d8a60)] [Visual] public VerticalEffectPlayer(GridPosition posToCheck, string effectKey, ObjectPtr<Entity> owner, bool playWhenRight, Vector2 offset, GridPosition edgeOffset) { }
        [Rva(0x12d86c0)] [Visual] public override bool EffectNeedPlay() { return default; }
        [Rva(0x12d88f0)] [Visual] public bool IsWorldRight() { return default; }
        [Rva(0x12d8990)] [Visual] public override void OnEffectPlayed(ObjectPtr<Effect> eff) { }
        protected VerticalEffectPlayer() { } // Placeholder: for subclasses and for loading snapshots
    }
}
