using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class ProjectileEffect : Effect
{
    public bool _resetMainDir;
    public SharedConsts.Direction _mainDir;
    public bool _rotate180Y;
    public float _randomAngle;
    public float _delayToPlay;
    public float _delayToFinish;
    public bool _allowAutoReuse;
    public int _preloadCnt;
    public bool _flipIfLeft;
    public Transform[] _inactiveOnFinish;
    public List<Transform> _inactiveOnHit;
    public ParticleSystem m_particleSystem;
    public Animator[] m_animators;
    public ParticleSystem[] m_particleSystems;

    public bool resetMainDir
    {
        [Rva(0x12ec350)] get { return _resetMainDir; }
    }
    public override int preloadCnt
    {
        [Rva(0x12ec2f0)] get { return _preloadCnt; }
    }
    public override SpawnLocation spawnLocation
    {
        [Rva(0x12ec3b0)] get { return default; }
    }
    public override bool useBodyDirection
    {
        [Rva(0x12ec410)] get { return default; }
    }
    public override bool holdByOwner
    {
        [Rva(0x12ec190)] get { return default; }
    }
    public override bool overwriteHeight
    {
        [Rva(0x12ec1f0)] get { return default; }
    }
    public override float heightOffset
    {
        [Rva(0x12ec130)] get { return default; }
    }
    public override float delayToPlay
    {
        [Rva(0x12ec070)] get { return _delayToPlay; }
    }
    public override bool allowAutoReuse
    {
        [Rva(0x12ebf70)] get { return _allowAutoReuse; }
    }
    public override float delayToRecycle
    {
        [Rva(0x12ec0d0)] get { return _delayToFinish; }
    }
    public ParticleSystem[] particleSystems
    {
        [Rva(0x12ec250)] get { return m_particleSystems; }
    }
    public Animator[] animators
    {
        [Rva(0x12ebfd0)] get { return m_animators; }
    }
    [Rva(0x12eb580)] public override void OnRecycle() { base.OnRecycle(); ClearTrailRenderers(); for (int i = 0; i < CollectionExtensions.SafeCount(_inactiveOnHit); i++) if (_inactiveOnHit[i] != null) GameObjectUtil.SetActiveIfNecessary(_inactiveOnHit[i].gameObject, false); }
    [Rva(0x12eaba0)] public override void DoPlay() { base.DoPlay(); }
    [Rva(0x12ead10)] public override void OnBeforePlay() {
        base.OnBeforePlay(); // The steps in between that rotate things are visual only, skipped
        for (int i = 0; i < _inactiveOnFinish.Length; i++) if (_inactiveOnFinish[i] != null) GameObjectUtil.SetActiveIfNecessary(_inactiveOnFinish[i].gameObject, true);
        for (int i = 0; i < CollectionExtensions.SafeCount(_inactiveOnHit); i++) if (_inactiveOnHit[i] != null) GameObjectUtil.SetActiveIfNecessary(_inactiveOnHit[i].gameObject, true);
        ClearTrailRenderers();
    }
    [Rva(0x12eb350)] public override void OnFinish() { base.OnFinish(); for (int i = 0; i < _inactiveOnFinish.Length; i++) if (_inactiveOnFinish[i] != null) GameObjectUtil.SetActiveIfNecessary(_inactiveOnFinish[i].gameObject, false); }
    [Rva(0x12eac60)] [Visual] public void ForceApplyPlaybackSpeedMultiplier(float speedMultiplier) { }
    [Rva(0x12eb490)] [Visual] public void OnProjectileHit() { }
    [Rva(0x12eb780)] [Visual] public override void UpdatePlaybackSpeed(float playbackSpeed) { base.UpdatePlaybackSpeed(playbackSpeed); }
    [Rva(0x12ebbc0)] [Visual] public void _ClearPlaybackSpeedSettings() { }
    [Rva(0x12eab10)] public override void Awake() { base.Awake(); m_particleSystem = GetComponentInChildren<ParticleSystem>(); }
    [Rva(0x12ebe50)] [Visual] public ProjectileEffect() { }
}
