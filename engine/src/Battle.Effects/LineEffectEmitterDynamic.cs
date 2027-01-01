using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class LineEffectEmitterDynamic : Effect.Behaviour, IEffectSource, IHookEffectBehaviour
{
    public string _startEffect;
    public string _midEffect;
    public string _endEffect;
    public Entity.MountPointType _startMountPointType;
    public Entity.MountPointType _endMountPointType;
    public bool _forceUpdatePositionOnPlay;
    public bool _finishIfEitherOfOwnersNotExist;
    public bool _finishIfEitherOfOwnersNotAliveOrReborn;
    public string _effectGeneratedOnTargetIfFinish;
    public string _effectGeneratedOnSourceIfFinish;
    public bool _pauseWhenDisappear;
    public bool _tweenEndPosition;
    public float _tweenDuration;
    public bool _forceLineUseWorldSpace;
    public bool _useSelfEffectOnly;
    public bool _fetchStartEndViaBuff;
    public string _buffKey;
    public bool _finishIfBuffNotExists;
    public string _buffKeyForFinish;
    public bool _checkBuffSourceForFinish;
    public bool _switchMaterialParamViaLR;
    public Vector2 _tilingValueLeft;
    public Vector2 _tilingValueRight;
    public Vector2 _offsetValueLeft;
    public Vector2 _offsetValueRight;
    public Vector3 _startPosOffset;
    public Vector3 _endPosOffset;
    public ObjectPtr<Entity> m_startPointOwner;
    public ObjectPtr<Entity> m_endPointOwner;
    public List<LineRenderer> m_lineRenderers;
    public ListDict<string, List<Material>> m_materialMap;
    public ObjectPtr<Effect> m_startEffect;
    public ObjectPtr<Effect> m_endEffect;
    public List<ObjectPtr<Effect>> m_midEffects;
    public bool m_fetchedStartEndViaBuff;
    public Vector3 m_startPosition;
    public Vector3 m_endPosition;
    public List<Vector3> m_midPositions;
    public float m_lerpTime;

    public bool finishIfBuffNotExists
    {
        [Rva(0x12bb170)] [Visual] get { return default; }
    }
    public bool hasStartEffect
    {
        [Rva(0x12bb290)] [Visual] get { return default; }
    }
    public bool hasMidEffect
    {
        [Rva(0x12bb230)] [Visual] get { return default; }
    }
    public bool hasEndEffect
    {
        [Rva(0x12bb1d0)] [Visual] get { return default; }
    }
    public bool tweenEndPosition
    {
        [Rva(0x12bb590)] [Visual] get { return default; }
    }
    public bool switchMaterialParamViaLR
    {
        [Rva(0x12bb530)] [Visual] get { return default; }
    }
    public Vector3 startPosOffset
    {
        [Rva(0x12bb4b0)] [Visual] get { return default; }
    }
    public Vector3 endPosOffset
    {
        [Rva(0x12bb0f0)] [Visual] get { return default; }
    }
    public virtual bool requiresEndPointOwner
    {
        [Rva(0x12b7230)] [Visual] get { return default; }
    }
    public Effect startEffect
    {
        [Rva(0x12bb2f0)] [Visual] get { return default; }
    }
    public Effect endEffect
    {
        [Rva(0x12baf30)] [Visual] get { return default; }
    }
    public Entity startPointOwner
    {
        [Rva(0x12bb440)] [Visual] get { return default; }
        [Rva(0x12bb690)] [Visual] set { }
    }
    public Entity endPointOwner
    {
        [Rva(0x12bb080)] [Visual] get { return default; }
        [Rva(0x12bb5f0)] [Visual] set { }
    }
    [Rva(0x12b7d50)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12b84b0)] [Visual] public void Update() { }
    [Rva(0x12ba4d0)] [Visual] public void _TryUpdateMaterialParam() { }
    [Rva(0x12b9560)] [Visual] public bool _TryDestroyIfOwnerNotExist() { return default; }
    [Rva(0x12b93f0)] [Visual] public bool _TryDestroyIfOwnerNotAliveOrReborn() { return default; }
    [Rva(0x12b91e0)] [Visual] public bool _TryDestroyIfBuffNotExist() { return default; }
    [Rva(0x12b8ab0)] [Visual] public void _PauseIfDisappear() { }
    [Rva(0x12b8850)] [Visual] public void _FetchStartEndViaBuff() { }
    [Rva(0x12b9a90)] [Visual] public void _TryUpdateEffects() { }
    [Rva(0x12b8e20)] [Visual] public void _RefreshMidPositions() { }
    [Rva(0x12b79c0)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12b77a0)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0x12b7740)] [Visual] public void ChangeEffectsExt(string ext) { }
    [Rva(0x12ba7d0)] [Visual] public void _UpdateMountPoint() { }
    [Rva(0x12b98c0)] [Visual] public virtual bool _TryGetStartPosition(out Vector3 position) { position = default; return default; }
    [Rva(0x12b96f0)] [Visual] public virtual bool _TryGetEndPosition(out Vector3 position) { position = default; return default; }
    [Rva(0x12bad30)] [Visual] public LineEffectEmitterDynamic() { }
}
