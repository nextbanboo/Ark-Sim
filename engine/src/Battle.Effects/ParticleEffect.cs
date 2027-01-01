using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class ParticleEffect : Effect
{
    public const string CHILD_NAME_ROTATION_Y = "rotation_y";
    public const string CHILD_NAME_ROTATION_Z = "rotation_z";
    public const string CHILD_NAME_STATIC_OFFSET = "static_offset";
    public const string CHILD_NAME_FLIP_X = "flip_x";
    public const float CHECK_IF_ALIVE_DELTA = 0.5f;
    public static WaitForSeconds s_checkIfAliveWait;
    public float _delayToPlay;
    public float _delayToFinish;
    public float _maxLifetime;
    public bool _randomPlayDelay;
    public bool _allowAutoReuse;
    public bool _usePlaybackSpeed;
    public float _limitedPlaybackSpeed;
    public int _preloadCnt;
    public bool _disableBattleEffectShrink;
    public RotateType _rotateType;
    public SpawnLocation _spawnLocation;
    public bool _leftIsDefault;
    public bool _useBodyRotation;
    public SharedConsts.Direction _mainDir;
    public bool _holdByOwner;
    public bool _overwriteHeight;
    public float _heightOffset;
    public Transform _rotationY;
    public Transform _rotationZ;
    public Transform _flipZ;
    public Transform[] _inactiveOnFinish;
    public bool _isLoop;
    public bool _ignoredByParticleEffectManager;
    public bool _toggleMeshRendererWhenPause;
    public Animator m_animator;
    public ParticleSystem m_particleSystem;
    public ParticleSystem[] m_particleSystems;
    public MeshRenderer[] m_meshRenderers;
    public bool m_restartOnNextResume;

    public bool isFourDir
    {
        [Rva(0x12ca820)] get { return _rotateType == (RotateType)2 || _rotateType == (RotateType)3; }
    }
    public float maxLifeTime
    {
        [Rva(0x12ca930)] get { return _maxLifetime; }
    }
    public override bool allowAutoReuse
    {
        [Rva(0x12ca520)] get { return _allowAutoReuse; }
    }
    public bool disableBattleEffectShrink
    {
        [Rva(0x12ca6a0)] get { return _disableBattleEffectShrink; }
    }
    public override int preloadCnt
    {
        [Rva(0x12cac10)] get { return _preloadCnt; }
    }
    public override SpawnLocation spawnLocation
    {
        [Rva(0x12cad00)] get { return _spawnLocation; }
    }
    public override bool useBodyDirection
    {
        [Rva(0x12cad70)] get { return _useBodyRotation; }
    }
    public override bool holdByOwner
    {
        [Rva(0x12ca7a0)] get { return _holdByOwner; }
    }
    public override bool overwriteHeight
    {
        [Rva(0x12caa60)] get { return _overwriteHeight; }
    }
    public override float heightOffset
    {
        [Rva(0x12ca720)] get { return _heightOffset; }
    }
    public override float delayToPlay
    {
        [Rva(0x12ca5a0)] get { return _delayToPlay; }
    }
    public override float delayToRecycle
    {
        [Rva(0x12ca620)] get { return _delayToFinish; }
    }
    public override bool randomPlayDelay
    {
        [Rva(0x12cac80)] get { return _randomPlayDelay; }
    }
    public override bool usePlaybackSpeed
    {
        [Rva(0x12cadf0)] get { return _usePlaybackSpeed; }
    }
    public override float limitedPlaybackSpeed
    {
        [Rva(0x12ca8b0)] get { return _limitedPlaybackSpeed; }
    }
    public ParticleSystem particleSystem
    {
        [Rva(0x12caae0)] get { return m_particleSystem; }
    }
    public ParticleSystem[] particleSystems
    {
        [Rva(0x12cab60)] get { return m_particleSystems; }
    }
    public MeshRenderer[] meshRenderers
    {
        [Rva(0x12ca9b0)] get { return m_meshRenderers; }
    }
    [Rva(0x12c9920)] public override void OnFinish() {
        base.OnFinish(); if (particleSystem == null) DLog.LogError(HGString.Format("particleSystem.Stop called but particleSystem is null. Use empty effect instead. name: [{0}]", name));
        for (int i = 0; i < CollectionExtensions.SafeCount(_inactiveOnFinish); i++) GameObjectUtil.SetActiveIfNecessary(_inactiveOnFinish[i].gameObject, false);
        // The particles themselves and ParticleEffectManager (which spawns fewer effects when there are too many) are visual only, skipped
    }
    [Rva(0x12c8bb0)] public override void DoPlay() { base.DoPlay(); }
    [Rva(0x12c95a0)] public override void OnBeforePlay() {
        base.OnBeforePlay(); m_restartOnNextResume = false; GameObjectUtil.SetActiveIfNecessary(particleSystem.gameObject, true);
        for (int i = 0; i < CollectionExtensions.SafeCount(_inactiveOnFinish); i++) GameObjectUtil.SetActiveIfNecessary(_inactiveOnFinish[i].gameObject, true);
        ClearTrailRenderers();
    }
    [Rva(0x12c8c50)] [Visual] public override void FaceTo(Vector3 direction) { }
    [Rva(0x12c9100)] [Visual] public override void Flip(bool flip) { }
    [Rva(0x12ca2e0)] public IEnumerator _CheckIfAlive() { return new __CheckIfAlive_d__77(0) { __4__this = this }; }
    [Rva(0x12ca0a0)] [Visual] public override void UpdatePlaybackSpeed(float playbackSpeed) { base.UpdatePlaybackSpeed(playbackSpeed); }
    [Rva(0x12c9b90)] public override void OnPausedUpdated(bool originIsPaused) {
        base.OnPausedUpdated(originIsPaused); if (particleSystem == null || originIsPaused == isPaused) return;
        GameObjectUtil.SetActiveIfNecessary(particleSystem.gameObject, !isPaused); if (!isPaused && m_restartOnNextResume) { m_restartOnNextResume = false; ClearTrailRenderers(); }
        if (_toggleMeshRendererWhenPause) { m_meshRenderers ??= GetComponentsInChildren<MeshRenderer>(true); foreach (var mesh in m_meshRenderers) GameObjectUtil.SetActiveIfNecessary(mesh.gameObject, !isPaused); }
    }
    [Rva(0x12c9f30)] public void SetPausedForSwitch(bool paused) { if (paused) m_restartOnNextResume = true; if (m_isPaused == paused) return; bool old = isPaused; m_isPaused = paused; OnPausedUpdated(old); }
    [Rva(0x12c97e0)] public override void OnEnable() { base.OnEnable(); StartCoroutine(_CheckIfAlive()); }
    [Rva(0x12c8ad0)] public override void Awake() { base.Awake(); m_particleSystem = GetComponentInChildren<ParticleSystem>(true); }
    [Rva(0x12c9e80)] public override void OnRecycle() { base.OnRecycle(); m_restartOnNextResume = false; }
    [Rva(0x12ca440)] [Visual] public ParticleEffect() { }
    static ParticleEffect() { } // .cctor 0x12ca3b0: static data is imported from original memory

    public enum RotateType
    {
        NONE = 0,
        FLIP_TWO_SIDE = 1,
        FOUR_DIRECTION = 2,
        FIXED_DIRECTION = 3,
        ANY_DIR = 4,
    }

    public sealed partial class __CheckIfAlive_d__77 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public ParticleEffect __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] [Visual] public __CheckIfAlive_d__77(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] [Visual] void IDisposable.Dispose() { }
        [Rva(0x12d84a0)] public bool MoveNext() {
            // The original waits on real time and checks whether the particles finished. Here it matches the original engine used for sampling: wait on game time; non-looping effects count as finished at the first check
            switch (__1__state)
            {
                case 0: __1__state = -1; if (__4__this._maxLifetime < 0f) break; __2__current = new WaitForSeconds(__4__this._maxLifetime); __1__state = 2; return true;
                case 1: __1__state = -1; if (!__4__this.m_isStarted || __4__this._isLoop) break; __4__this.FinishMe(true); return false;
                case 2: __1__state = -1; __4__this.FinishMe(false); return false;
                default: return false;
            }
            if (__4__this.particleSystem == null) return false; __2__current = s_checkIfAliveWait; __1__state = 1; return true;
        }
        [Rva(0x12d8670)] [Visual] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __CheckIfAlive_d__77() { } // Placeholder: for subclasses and for loading snapshots
    }
}
