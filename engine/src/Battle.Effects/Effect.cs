using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public abstract partial class Effect : Torappu.Fx.BasicEffect, IEffectSource, IReusableObject, Torappu.ObjectPool.IReusable, IPtrObject
{
    public const string CHILD_NAME_BODY_TRANSFORM = "body";
    public static uint s_globalCounter;
    public Transform _bodyTransofrm;
    public List<SubFXDelayConfig> _subFXDelayConfigs;
    public ObjectPtr<Entity> m_owner;
    public Behaviour[] m_behaviours;
    public Vector3 m_originScale;
    public float m_baseVisualScale;
    public Vector3 m_dynamicScale;
    public bool m_isStarted;
    public bool m_isFinished;
    public bool m_isPaused;
    public bool m_isPausedByOthers;
    public float m_playbackSpeed;
    public TrailRenderer[] m_trailRenderers;
    public List<LineRenderer> m_lineRenderers;
    public float[] m_originTrailTimes;
    public float[] m_originTrailMinVertexDistances;
    public Coroutine m_coroutine;
    public List<Behaviour> m_pauseByBehaviours;
    public bool m_needStopParticleSystemWhenRecycle;
    public Torappu.Fx.FxDelay m_mainFxDelay;
    public ListDict<Transform, SubFXDelay> m_subFxDelayConfig;
    public Torappu.Fx.FxLODSetting m_lodSetting;

    public string effectKey { get; set; }
    public PlayerSide playerSide { get; set; }
    public uint instanceUid { get; set; }
    public abstract bool allowAutoReuse { get; }
    public abstract int preloadCnt { get; }
    public abstract SpawnLocation spawnLocation { get; }
    public abstract bool useBodyDirection { get; }
    public abstract bool holdByOwner { get; }
    public virtual bool overwriteHeight
    {
        [Rva(0x12a65d0)] get { return false; }
    }
    public virtual float heightOffset
    {
        [Rva(0x12a6240)] get { return 0.0f; }
    }
    public bool stickToGroundPlane
    {
        [Rva(0x12a6750)] get { throw new NoImpl(0x12a6750); }
    }
    public virtual float delayToPlay
    {
        [Rva(0x12a60a0)] get { return 0f; }
    }
    public virtual float delayToRecycle
    {
        [Rva(0x12a6100)] get { return 0.0f; }
    }
    public virtual bool randomPlayDelay
    {
        [Rva(0x12a66f0)] get { return false; }
    }
    public virtual bool usePlaybackSpeed
    {
        [Rva(0x12a69e0)] get { return false; }
    }
    public virtual float limitedPlaybackSpeed
    {
        [Rva(0x12a6450)] get { return -1f; }
    }
    public bool isFinished
    {
        [Rva(0x12a6300)] get { return m_isFinished; }
    }
    public bool isPaused
    {
        [Rva(0x12a63c0)] get { return m_isPaused || m_isPausedByOthers || m_pauseByBehaviours.Count>0; }
        [Rva(0x12a6bc0)] set { if(m_isPaused==value)return; var old=isPaused;m_isPaused=value;OnPausedUpdated(old); }
    }
    public bool isPausedByOthers
    {
        [Rva(0x12a6360)] get { return m_isPausedByOthers; }
    }
    public float playbackSpeed
    {
        [Rva(0x12a6630)] get { return m_playbackSpeed; }
        [Rva(0x12a6cd0)] set { m_playbackSpeed = value; }
    }
    public Transform bodyTransform
    {
        [Rva(0x12a6040)] get { return _bodyTransofrm; }
    }
    public TrailRenderer[] trailRenderers
    {
        [Rva(0x12a67d0)] get { if(m_trailRenderers==null){m_trailRenderers=GetComponentsInChildren<TrailRenderer>(true);m_originTrailTimes=new float[m_trailRenderers?.Length??0];m_originTrailMinVertexDistances=new float[m_trailRenderers?.Length??0];for(int i=0;i<(m_trailRenderers?.Length??0);i++){m_originTrailTimes[i]=m_trailRenderers[i].time;m_originTrailMinVertexDistances[i]=m_trailRenderers[i].minVertexDistance;}}return m_trailRenderers; }
    }
    public float[] originTrailTimes
    {
        [Rva(0x12a6570)] get { return m_originTrailTimes; }
    }
    public float[] originTrailMinVertexDistances
    {
        [Rva(0x12a6510)] get { return m_originTrailMinVertexDistances; }
    }
    public Torappu.Fx.FxLODSetting lodSetting
    {
        [Rva(0x12a64b0)] get { return m_lodSetting; }
    }
    public float scale
    {
        [Rva(0x12a6db0)] set { throw new NoImpl(0x12a6db0); }
    }
    public Vector3 dynamicScale
    {
        [Rva(0x12a6160)] get { throw new NoImpl(0x12a6160); }
        [Rva(0x12a6a40)] set { throw new NoImpl(0x12a6a40); }
    }
    [Rva(0x12a2a20)] public void Play(Entity entity, Vector3 direction, float playbackSpeed) { if(entity==null)return;if(useBodyDirection){var v=SharedConsts.FOUR_WAYS[(int)entity.direction];direction=new Vector3(v.x,v.y,0f);} _InitLocationFromEntity(entity); _PlayInternal(direction,playbackSpeed); }
    [Rva(0x12a31e0)] public void SetLocalEulerAngle(Vector3 angle) { throw new NoImpl(0x12a31e0); }
    [Rva(0x12a28a0)] public void Play(float playbackSpeed) { _InitLocation(false);_PlayInternal(Defaults.EFFECT_DIRECTION,playbackSpeed); }
    [Rva(0x12a3060)] public void Play(Vector3 direction, float playbackSpeed, bool useOverwriteHeight) { throw new NoImpl(0x12a3060); }
    [Rva(0x12a2c90)] public void Play(ILocatable locatable, Vector3 direction, float playbackSpeed, Entity owner) {
        var pos = locatable is Entity entity ? _GetEntityMapPosition(entity) : locatable.mapPositionV3;
        if (overwriteHeight) pos.z = -heightOffset;
        transform.localPosition = pos;
        _ResetRootVisualScale();
        if (owner != null) _SetOwner(owner);
        _PlayInternal(direction, playbackSpeed);
    }
    [Rva(0x12a12d0)] public void FinishMe(bool immediately) { if(m_isFinished)return;m_isFinished=true;if(m_coroutine!=null){BattleController.instance.StopCoroutine(m_coroutine);m_coroutine=null;}for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnFinish();OnFinish();if(!MathUtil.GT(delayToRecycle,0f)||immediately)Torappu.ObjectPool.PoolManager.Recycle(this);else{if(holdByOwner && BattleController.hasInstance)BattleController.instance.ThrowEffect(this);Torappu.ObjectPool.PoolManager.Recycle(this,delayToRecycle);} }
    [Rva(0x12a2360)] public virtual void OnFinish() { }
    [Rva(0x12a1ce0)] public virtual void OnBeforePlay() { if(m_mainFxDelay!=null)m_mainFxDelay.enabled=true;foreach(var pair in m_subFxDelayConfig){var c=pair.Value;if(c.coroutine!=null){BattleController.instance.StopCoroutine(c.coroutine);c.coroutine=null;}c.coroutine=BattleController.instance.StartCoroutine(_DelayToActiveGameObject(c));} }
    [Rva(0x12a1a90)] public virtual void OnAllocate()
    {
        instanceUid = ++s_globalCounter;
        m_isStarted = false;
        m_isFinished = false;
        m_isPaused = false;
        m_isPausedByOthers = false;
        m_owner = (Entity)null;
        playerSide = default;
        m_pauseByBehaviours.Clear();
        _ResetRootVisualScale();
        if (lodSetting != null && !Torappu.Grading.GradingController.instance.GetGradingSetting(6)) lodSetting.ApplyLowDetail();
    }
    [Rva(0x12a2570)] public virtual void OnRecycle() { if(m_mainFxDelay!=null)m_mainFxDelay.OnRecycle();foreach(var pair in m_subFxDelayConfig){var c=pair.Value;if(c.coroutine!=null){BattleController.instance.StopCoroutine(c.coroutine);c.coroutine=null;}}if(!MathUtil.Equals(m_playbackSpeed,1f)){m_playbackSpeed=1f;UpdatePlaybackSpeed(1f);}for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnRecycle();_ResetRootVisualScale(); }
    [Rva(0x12a1860)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x12a1860); }
    [Rva(0x12a0870)] public virtual void Awake()
    {
        if (_bodyTransofrm == null) _bodyTransofrm = transform;
        m_originScale = transform.localScale;
        m_baseVisualScale = 1f;
        m_dynamicScale = Vector3.one;
        m_behaviours = GetComponents<Behaviour>();
        for (int i = 0; i < m_behaviours.Length; ++i)
        {
            m_behaviours[i].Init(this);
            m_needStopParticleSystemWhenRecycle |= m_behaviours[i].needStopParticleSystemWhenRecycle;
        }
        m_mainFxDelay = GetComponent<Torappu.Fx.FxDelay>();
        m_lodSetting = GetComponent<Torappu.Fx.FxLODSetting>();
        if (CollectionExtensions.IsNullOrEmpty(_subFXDelayConfigs)) return;
        foreach (var config in _subFXDelayConfigs)
        {
            var delay = new SubFXDelay { data = config, delayRuntime = config.delayTime };
            m_subFxDelayConfig[config.transform] = delay;
        }
    }
    [Rva(0x12a58d0)] public void _UpdateSubDelay() { throw new NoImpl(0x12a58d0); }
    [Rva(0x12a1f40)] public void OnDestroy() { throw new NoImpl(0x12a1f40); }
    [Rva(0x12a2120)] public virtual void OnEnable() { if(m_mainFxDelay!=null)m_mainFxDelay.enabled=false;foreach(var pair in m_subFxDelayConfig){var c=pair.Value;if(c.coroutine!=null)BattleController.instance.StopCoroutine(c.coroutine);c.coroutine=BattleController.instance.StartCoroutine(_DelayToActiveGameObject(c));} }
    [Rva(0x12a0f50)] public virtual void FaceTo(Vector3 direction) {
        MapUtil.FaceTo2d(_bodyTransofrm, new Vector2(direction.x, direction.y));
    }
    [Rva(0x12a1600)] public virtual void Flip(bool flip) { throw new NoImpl(0x12a1600); }
    [Rva(0x12a0cd0)] public virtual Vector3 BodyDirection() { throw new NoImpl(0x12a0cd0); }
    [Rva(0x12a0e50)] public virtual void DoPlay() { for(int i=0;i<m_behaviours.Length;i++) m_behaviours[i].OnPlay();m_isStarted=true; }
    [Rva(0x12a3440)] public virtual void UpdatePlaybackSpeed(float playbackSpeed) { if(m_mainFxDelay!=null)m_mainFxDelay.playbackSpeed=playbackSpeed;foreach(var pair in m_subFxDelayConfig)pair.Value.delayRuntime=pair.Value.data.delayTime/playbackSpeed; }
    [Rva(0x12a3370)] public bool SetPaused(bool value) { throw new NoImpl(0x12a3370); }
    [Rva(0x12a32a0)] public bool SetPausedByOthers(bool value) { if(m_isPausedByOthers==value)return false;bool was=isPaused;m_isPausedByOthers=value;OnPausedUpdated(was);return true; }
    [Rva(0x12a23c0)] public virtual void OnPausedUpdated(bool originIsPaused) {
        if (originIsPaused == isPaused) return;
        for (int i = 0; i < m_behaviours.Length; i++)
            m_behaviours[i].OnPaused(isPaused);
    }
    [Rva(0x12a0d60)] public virtual void ClearTrailRenderers() { for(int i=0;i<(trailRenderers?.Length??0);i++) m_trailRenderers[i].Clear(); }
    [Rva(0x12a5040)] public void _PlayInternal(Vector3 direction, float playbackSpeed) { if(limitedPlaybackSpeed>=0f){float n=MathUtil.IsZero(Time.timeScale)?limitedPlaybackSpeed:limitedPlaybackSpeed/Time.timeScale;if(n<=playbackSpeed)playbackSpeed=n;}if(usePlaybackSpeed && !MathUtil.Equals(m_playbackSpeed,playbackSpeed)){m_playbackSpeed=playbackSpeed;UpdatePlaybackSpeed(playbackSpeed);}FaceTo(direction);OnBeforePlay();if(MathUtil.GT(delayToPlay,0f)){float delay=randomPlayDelay?RandomUtil.Range(0f,delayToPlay):delayToPlay;m_coroutine=GameObjectUtil.InvokeAsync(BattleController.instance,new System.Action(DoPlay),delay/playbackSpeed,false);}else DoPlay(); }
    [Rva(0x12a4ee0)] public void _LimitedPlaybackSpeed(ref float playbackSpeed) { throw new NoImpl(0x12a4ee0); }
    [Rva(0x12a5670)] public void _SetOwner(Entity entity) { m_owner=entity; }
    [Rva(0x12a3620)] public void _ApplyRootVisualScale() { transform.localScale=new Vector3((m_originScale.x*m_dynamicScale.x)*m_baseVisualScale,(m_originScale.y*m_dynamicScale.y)*m_baseVisualScale,(m_originScale.z*m_dynamicScale.z)*m_baseVisualScale); }
    [Rva(0x12a5500)] public void _ResetRootVisualScale() { m_baseVisualScale=1f;m_dynamicScale=Vector3.one; _ApplyRootVisualScale(); }
    [Rva(0x12a3930)] public void _InitLocationFromEntity(Entity entity)
    {
        _SetOwner(entity);
        _ResetRootVisualScale();
        var location = spawnLocation;
        switch (location)
        {
            case SpawnLocation.FOOT_POINT:
            {
                var foot = entity.footMountPoint;
                if (foot == null)
                {
                    DLog.LogError(HGString.Format("Entity {0} doesn't have foot mount point, effect name {1}", entity.name, name));
                    return;
                }
                transform.localPosition = foot.mapPositionV3;
                transform.rotation = entity.graphicFootTransform.rotation;
                break;
            }
            case SpawnLocation.HIT_POINT:
            case SpawnLocation.HEAD_POINT:
            {
                var point = location == SpawnLocation.HIT_POINT ? entity.hitMountPoint : entity.headMountPoint;
                if (point == null)
                {
                    string message = location == SpawnLocation.HIT_POINT
                        ? "Entity {0} doesn't have hit mount point, effect name {1}"
                        : "Entity {0} doesn't have head mount point, effect name {1}";
                    DLog.LogError(HGString.Format(message, entity.name, name));
                    return;
                }
                transform.localPosition = point.mapPositionV3;
                if (entity.graphicTransform != null) transform.rotation = entity.graphicTransform.rotation;
                break;
            }
            case SpawnLocation.MUZZLE_POINT:
            case SpawnLocation.MUZZLE_POINT_WITHOUT_ROTATION:
            {
                var point = entity.muzzleMountPoint;
                if (point == null)
                {
                    DLog.LogError(HGString.Format("Entity {0} doesn't have muzzle mount point, effect name {1}", entity.name, name));
                    return;
                }
                transform.localPosition = point.mapPositionV3;
                transform.rotation = location == SpawnLocation.MUZZLE_POINT ? point.m_transform.rotation : Quaternion.identity;
                break;
            }
            case SpawnLocation.GROUND_CENTER:
                transform.localPosition = _GetEntityMapPosition(entity);
                transform.rotation = entity.transform.rotation;
                break;
            case SpawnLocation.GROUND_CENTER_WITH_ZERO_HEIGHT:
            case SpawnLocation.GROUND_CENTER_WITH_HIGHLAND_HEIGHT:
            {
                var pos = _GetEntityMapPosition(entity);
                pos.z = location == SpawnLocation.GROUND_CENTER_WITH_ZERO_HEIGHT ? 0f :
                    -Map.instance.GetTileHeight(TileData.HeightType.HIGHLAND);
                transform.localPosition = pos;
                transform.rotation = entity.transform.rotation;
                break;
            }
            case SpawnLocation.TILE_CENTER:
            case SpawnLocation.GROUND_CENTER_WITH_TILE_HEIGHT:
            {
                var pos = _GetEntityMapPosition(entity);
                var grid = GridPosition.FromVectorPosition(pos);
                if (!Map.instance.CheckGridValid(grid)) break;
                var tile = Map.instance.GetTile(grid);
                if (tile == null) break;
                if (location == SpawnLocation.TILE_CENTER)
                {
                    transform.localPosition = tile.transform.localPosition;
                    transform.rotation = tile.transform.rotation;
                }
                else
                {
                    pos.z = tile.transform.localPosition.z;
                    transform.localPosition = pos;
                    transform.rotation = entity.transform.rotation;
                }
                break;
            }
            case SpawnLocation.CAMERA:
                _SetEffectLikeCameraEffect();
                break;
            case SpawnLocation.MP_SPECIAL_0:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_0));
                break;
            case SpawnLocation.MP_SPECIAL_1:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_1));
                break;
            case SpawnLocation.MP_SPECIAL_2:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_2));
                break;
            case SpawnLocation.MP_SPECIAL_3:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_3));
                break;
            case SpawnLocation.MP_SPECIAL_4:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_4));
                break;
            case SpawnLocation.MP_SPECIAL_5:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_5));
                break;
            case SpawnLocation.MP_SPECIAL_6:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_6));
                break;
            case SpawnLocation.MP_SPECIAL_7:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_7));
                break;
            case SpawnLocation.MP_SPECIAL_8:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_8));
                break;
            case SpawnLocation.MP_SPECIAL_9:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_9));
                break;
            case SpawnLocation.MP_SPECIAL_10:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_10));
                break;
            case SpawnLocation.MP_SPECIAL_11:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_11));
                break;
            case SpawnLocation.MP_SPECIAL_12:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_12));
                break;
            case SpawnLocation.MP_SPECIAL_13:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_13));
                break;
            case SpawnLocation.MP_SPECIAL_14:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_14));
                break;
            case SpawnLocation.MP_SPECIAL_15:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_15));
                break;
            case SpawnLocation.MP_SPECIAL_16:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_16));
                break;
            case SpawnLocation.MP_SPECIAL_17:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_17));
                break;
            case SpawnLocation.MP_SPECIAL_18:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_18));
                break;
            case SpawnLocation.MP_SPECIAL_19:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_19));
                break;
            case SpawnLocation.MP_SPECIAL_20:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_20));
                break;
            case SpawnLocation.MP_SPECIAL_21:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_21));
                break;
            case SpawnLocation.MP_SPECIAL_22:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_22));
                break;
            case SpawnLocation.MP_SPECIAL_23:
                _SetPosAndRotToMountPoint(entity, entity.GetMountPointForEffect(Entity.MountPointType.SPECIAL_23));
                break;
            default:
                transform.position = entity.transform.position;
                transform.rotation = Quaternion.identity;
                break;
        }
        if (overwriteHeight)
        {
            var pos = transform.localPosition;
            pos.z = -(entity.height + heightOffset);
            transform.localPosition = pos;
        }
        if (holdByOwner) entity.HoldEffect(this);
    }
    [Rva(0x12a37c0)] public static Vector3 _GetEntityMapPosition(Entity entity) { return !entity.alive && Map.hasInstance ? Map.instance.WorldToMapPositionV3(entity.transform.position):entity.mapPositionV3; }
    [Rva(0x12a5710)] public void _SetPosAndRotToMountPoint(Entity entity, MountPoint mountPoint) {
        if (mountPoint == null)
        {
            if (entity != null) DLog.LogError(HGString.Format("Entity {0} doesn't have special mount point, effect name {1}", entity.name, name));
            return;
        }
        transform.localPosition = mountPoint.mapPositionV3;
        transform.rotation = mountPoint.m_transform.rotation;
    }
    [Rva(0x12a55a0)] public void _SetEffectLikeCameraEffect() { throw new NoImpl(0x12a55a0); }
    [Rva(0x12a4960)] public void _InitLocation(bool useOverwriteHeight)
    {
        switch (spawnLocation)
        {
            case SpawnLocation.GROUND_CENTER:
            {
                var grid = GridPosition.FromVectorPosition(transform.localPosition);
                if (Map.instance.CheckGridValid(grid))
                {
                    var tile = Map.instance.GetTile(grid);
                    transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, tile.mapPositionV3.z);
                }
                else transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, 0f);
                break;
            }
            case SpawnLocation.GROUND_CENTER_WITH_ZERO_HEIGHT:
                transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, 0f);
                if (BattleController.hasInstance)
                    UnityExtensions.SetPositionZ(transform, BattleController.instance.map.anchorTransform.position.z);
                break;
            case SpawnLocation.CAMERA:
                _SetEffectLikeCameraEffect();
                break;
            case SpawnLocation.GROUND_CENTER_WITH_HIGHLAND_HEIGHT:
                transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y,
                    -Map.instance.GetTileHeight(TileData.HeightType.HIGHLAND));
                break;
        }
        if (useOverwriteHeight && overwriteHeight)
        {
            var pos = transform.localPosition;
            pos.z = -heightOffset;
            transform.localPosition = pos;
        }
    }
    [Rva(0x12a3700)] public IEnumerator _DelayToActiveGameObject(SubFXDelay config) { return new __DelayToActiveGameObject_d__125(0){config=config}; }
    [Rva(0x12a1030)] public static void FinishEffects(IList<ObjectPtr<Effect>> effects) { for(int i=0;i<effects.Count;i++)if(effects[i].isValid)effects[i].Lock().FinishMe(false);effects.Clear(); }
    [Rva(0x12a19a0)] public List<LineRenderer> GetLineRenderers() { return m_lineRenderers ??= new List<LineRenderer>(GetComponentsInChildren<LineRenderer>(true)); }
    [Rva(0x12a5e70)] public Effect() {
        m_owner = (Entity)null;
        m_originScale = Vector3.one;
        m_baseVisualScale = 1f;
        m_dynamicScale = Vector3.one;
        m_playbackSpeed = 1f;
        m_pauseByBehaviours = new();
        m_subFxDelayConfig = new();
    }

    public partial class Behaviour : MonoBehaviour
    {
        public Effect effect { get; set; }
        public ObjectPtr<Entity> owner
        {
            [Rva(0x129b210)] get { return effect.m_owner; }
        }
        public SpawnLocation spawnLocation
        {
            [Rva(0x129b3d0)] get { return effect.spawnLocation; }
        }
        public bool isPaused
        {
            [Rva(0x129b100)] get { return effect.isPaused; }
            [Rva(0x129b520)] set { effect.isPaused = value; }
        }
        public virtual bool needStopParticleSystemWhenRecycle
        {
            [Rva(0x129b1b0)] get { return false; }
        }
        public float playbackSpeed
        {
            [Rva(0x129b2e0)] get { return effect.m_playbackSpeed; }
        }
        public bool isFinished
        {
            [Rva(0x129af90)] get { return effect == null || effect.isFinished; }
        }
        [Rva(0x129a9e0)] public virtual void Init(Effect effect) { this.effect = effect; }
        [Rva(0x12981e0)] public virtual void OnPlay() { }
        [Rva(0x1298180)] public virtual void OnFinish() { }
        [Rva(0x129ab50)] public virtual void OnRecycle() { }
        [Rva(0x129aa90)] public virtual void OnPaused(bool paused) { }
        [Rva(0x129aaf0)] [Visual] public virtual void OnPostImport() { }
        [Rva(0x129abb0)] public void SetBehaviourPause(bool paused)
        {
            var before = effect.m_pauseByBehaviours.Count > 0;
            if (paused)
            {
                if (!effect.m_pauseByBehaviours.Contains(this)) effect.m_pauseByBehaviours.Add(this);
            }
            else if (effect.m_pauseByBehaviours.Contains(this)) effect.m_pauseByBehaviours.Remove(this);
            if (before != effect.m_pauseByBehaviours.Count > 0) effect.OnPausedUpdated(before);
        }
        [Rva(0x129a7e0)] public void FaceTo(Vector3 direction) { effect.FaceTo(direction); }
        [Rva(0x129a8f0)] public void Flip(bool flip) { effect.Flip(flip); }
        [Rva(0x129aed0)] public Behaviour() { }
    }

    public enum SpawnLocation
    {
        NONE = 0,
        FOOT_POINT = 1,
        HIT_POINT = 2,
        MUZZLE_POINT = 3,
        HEAD_POINT = 4,
        GROUND_CENTER = 5,
        MUZZLE_POINT_WITHOUT_ROTATION = 6,
        GROUND_CENTER_WITH_ZERO_HEIGHT = 7,
        MP_SPECIAL_0 = 8,
        MP_SPECIAL_1 = 9,
        MP_SPECIAL_2 = 10,
        MP_SPECIAL_3 = 11,
        CAMERA = 12,
        MP_SPECIAL_4 = 13,
        MP_SPECIAL_5 = 14,
        MP_SPECIAL_6 = 15,
        MP_SPECIAL_7 = 16,
        TILE_CENTER = 17,
        MP_SPECIAL_8 = 18,
        MP_SPECIAL_9 = 19,
        MP_SPECIAL_10 = 20,
        MP_SPECIAL_11 = 21,
        MP_SPECIAL_12 = 22,
        MP_SPECIAL_13 = 23,
        MP_SPECIAL_14 = 24,
        MP_SPECIAL_15 = 25,
        GROUND_CENTER_WITH_TILE_HEIGHT = 26,
        MP_SPECIAL_16 = 27,
        MP_SPECIAL_17 = 28,
        MP_SPECIAL_18 = 29,
        MP_SPECIAL_19 = 30,
        MP_SPECIAL_20 = 31,
        MP_SPECIAL_21 = 32,
        MP_SPECIAL_22 = 33,
        MP_SPECIAL_23 = 34,
        GROUND_CENTER_WITH_HIGHLAND_HEIGHT = 35,
    }

    public partial class SubFXDelayConfig
    {
        public Transform transform;
        public float delayTime;

        [Rva(0x52acc0)] [Visual] public SubFXDelayConfig() { }
    }

    public partial class SubFXDelay
    {
        public SubFXDelayConfig data;
        public float delayRuntime;
        public Coroutine coroutine;

        [Rva(0x52acc0)] [Visual] public SubFXDelay() { }
    }

    public sealed partial class __DelayToActiveGameObject_d__125 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public SubFXDelay config;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] [Visual] public __DelayToActiveGameObject_d__125(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] [Visual] void IDisposable.Dispose() { }
        [Rva(0x12af670)] [Visual] public bool MoveNext() { return default; }
        [Rva(0x12af7c0)] [Visual] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DelayToActiveGameObject_d__125() { } // Placeholder: for subclasses and for loading snapshots
    }
}
