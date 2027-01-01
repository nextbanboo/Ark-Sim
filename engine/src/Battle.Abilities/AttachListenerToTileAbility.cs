using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AttachListenerToTileAbility : CastOnTileAbility
{
    public AttachEffectSetting[] _effectSettings;
    public bool _dontCreateNewEffectWhenCastedTimesSame;
    public bool _playAudioWhenEffectChanged;
    public string _audioSignal;
    public bool _fixCastToTarget;
    public bool _fixCastDirectly;
    public bool _fixClearOnEnd;
    public float _duration;
    public string _durationBlackboardKey;
    public const int DEFAULT_MAX_CASTED_TIMES = 100000;
    public AttachableTileListener[] m_listeners;
    public Dictionary<Tile, int> m_tileCastedStatus;
    public object m_castedEffectHolder;
    public Dictionary<Tile, Tile.SharedEffectHandle> m_castedTileEffect;
    public Dictionary<Tile, string> m_tileEndEffectKeyWhenClear;
    public Dictionary<Tile, string> m_tileEndAudioSignalWhenClear;
    public int m_maxCastedTimes;
    public FP m_attachDuration;
    public Dictionary<Tile, PeriodicTimer> m_tileTimers;
    public List<Tile> m_expiredTilesCache;

    public Dictionary<Tile, int> tileCastedStatus
    {
        [Rva(0xf8c460)] get { return m_tileCastedStatus; }
    }
    public override bool isReady
    {
        [Rva(0xf8c400)] get { return true; }
    }
    [Rva(0xf89440)] public override bool CheckIsDamageOrHealSource() { return false; }
    [Rva(0xf89ba0)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xf89a00)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xf89a00); }
    [Rva(0xf88af0)] public override void Awake() { base.Awake();m_listeners=GetComponents<AttachableTileListener>();for(int i=0;i<m_listeners.Length;i++)m_listeners[i].Init(this); }
    [Rva(0xf897d0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);foreach(var l in m_listeners)l.DoSetData(options);m_attachDuration=(FP)(string.IsNullOrEmpty(_durationBlackboardKey)?_duration:blackboard.GetFloatOrDefault(_durationBlackboardKey,_duration,true));m_maxCastedTimes=blackboard.GetIntOrDefault("max_cast_cnt",100000,true); }
    [Rva(0xf894a0)] public override void DoAttach(Entity owner) { base.DoAttach(owner);BattleController.instance.eventPool.On((BattleEvent)43,_OnUnitReborn);BattleController.instance.eventPool.On((BattleEvent)28,_OnRallyPointReborn); }
    [Rva(0xf89640)] public override void DoDetach() { base.DoDetach();BattleController.instance.eventPool.Remove((BattleEvent)43,_OnUnitReborn);BattleController.instance.eventPool.Remove((BattleEvent)28,_OnRallyPointReborn); }
    [Rva(0xf89d00)] public override void OnCastEnd(FinishReason reason) { throw new NoImpl(0xf89d00); }
    [Rva(0xf8a880)] public override void Reset() { base.Reset();_ClearListeners();_ClearEffects(); }
    [Rva(0xf89db0)] public override void OnDetached() { base.OnDetached();foreach(var l in m_listeners)l.OnDetached();_ClearListeners();_ClearEffects(); }
    [Rva(0xf8b350)] public void _ClearListeners() { foreach(var p in m_tileCastedStatus)foreach(var l in m_listeners){l.RemoveTile(p.Key);p.Key.RemoveListener(l);}m_tileCastedStatus.Clear();m_tileTimers.Clear(); }
    [Rva(0xf8af50)] public void _ClearEffects() { foreach(var p in m_castedTileEffect){m_tileEndEffectKeyWhenClear.TryGetValue(p.Key,out var key);m_tileEndAudioSignalWhenClear.TryGetValue(p.Key,out var audio);if(!string.IsNullOrEmpty(key))BattleController.instance.CreateEffect(key,p.Key,owner,1f);if(!string.IsNullOrEmpty(audio))BattleController.PlayAudioAtPos("ON_CUSTOM_TRIGGER",audio,p.Key.worldPosition,owner);p.Value.Release();}m_castedTileEffect.Clear();m_tileEndEffectKeyWhenClear.Clear();m_tileEndAudioSignalWhenClear.Clear(); }
    [Rva(0xf88e60)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) {
        if (_fixCastToTarget && !base.CastToTarget(target, finishCb, firstAttack)) return false;
        if (selector != null && target != null)
            foreach (var tile in selector.FindTiles(target.mapPosition)) AttachToTile(tile, out _);
        return true;
    }
    [Rva(0xf88c00)] public override bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0xf88c00); }
    [Rva(0xf89ec0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(m_attachDuration<=FP.Zero || m_tileTimers.Count==0)return;m_expiredTilesCache.Clear();foreach(var p in m_tileTimers)if(p.Value.Update(deltaTime))m_expiredTilesCache.Add(p.Key);for(int i=0;i<m_expiredTilesCache.Count;i++)RemoveTileListener(m_expiredTilesCache[i]);m_expiredTilesCache.Clear(); }
    [Rva(0xf88600)] public void AttachToTile(Tile tile, out bool newTile) { newTile=false;if(selector!=null && !selector.ValidateTile(tile))return;if(m_tileCastedStatus.ContainsKey(tile))m_tileCastedStatus[tile]=MathUtil.Min(m_tileCastedStatus[tile]+1,m_maxCastedTimes);else{newTile=true;m_tileCastedStatus.Add(tile,1);foreach(var l in m_listeners){tile.AddListener(l);l.AddTile(tile);l.OnRefresh(tile);}DoEmitAudioSignalForSpellOn();}foreach(var l in m_listeners)l.OnCasted(tile,m_tileCastedStatus[tile]);if(m_attachDuration>FP.Zero){if(!m_tileTimers.TryGetValue(tile,out var timer)){timer=new PeriodicTimer();m_tileTimers.Add(tile,timer);}timer.Reset(m_attachDuration,true);}_HoldCastedEffectOnTile(tile); }
    [Rva(0xf8b5a0)] public void _HoldCastedEffectOnTile(Tile tile)
    {
        string effectKey = string.Empty;
        string audioSignal = string.Empty;
        string endAudioSignal = string.Empty;
        string startEffectKey = string.Empty;
        string endEffectKey = string.Empty;
        for (int i = CollectionExtensions.SafeCount(_effectSettings) - 1; i >= 0; --i)
        {
            if (_effectSettings[i].castedTimeThreshold != m_tileCastedStatus[tile]) continue;
            effectKey = _effectSettings[i].effectKey;
            audioSignal = _effectSettings[i].audioSignal;
            endAudioSignal = _effectSettings[i].endAudioSignal;
            startEffectKey = _effectSettings[i].startEffectKey;
            endEffectKey = _effectSettings[i].endEffectKey;
            break;
        }
        if (!string.IsNullOrEmpty(effectKey))
        {
            effectKey = Tile.ResolveSharedEffectKey(effectKey, owner);
            if (!m_castedTileEffect.TryGetValue(tile, out var handle) || !_dontCreateNewEffectWhenCastedTimesSame ||
                !handle.hasEffectOrPending || !string.Equals(effectKey, handle.resolvedEffectKey))
            {
                if (handle.isValid && string.Equals(handle.effectKey, effectKey))
                    handle.Refresh(true);
                else
                {
                    handle.Release();
                    m_castedTileEffect[tile] = tile.AcquireSharedEffect(effectKey, m_castedEffectHolder, null);
                }
                if (!string.IsNullOrEmpty(startEffectKey))
                    BattleController.instance.CreateEffect(startEffectKey, tile, owner, 1f);
                if (_playAudioWhenEffectChanged)
                    BattleController.PlayAudioAtPos("ON_CUSTOM_TRIGGER", _audioSignal, owner.worldPosition, null);
            }
            if (m_castedTileEffect.ContainsKey(tile)) m_tileEndEffectKeyWhenClear[tile] = endEffectKey;
        }
        if (!string.IsNullOrEmpty(audioSignal))
            BattleController.PlayAudioAtPos("ON_CUSTOM_TRIGGER", audioSignal, tile.worldPosition, owner);
        if (!string.IsNullOrEmpty(endAudioSignal)) m_tileEndAudioSignalWhenClear[tile] = endAudioSignal;
    }
    [Rva(0xf8ae60)] public Tile.SharedEffectHandle _AcquireSharedTileEffect(Tile tile, string effectKey, object holder) { throw new NoImpl(0xf8ae60); }
    [Rva(0xf8bfc0)] public void _OnUnitReborn(object arg) { var e=arg as Entity;if(e==null)return;foreach(var l in m_listeners)l.OnUnitReborn(e); }
    [Rva(0xf8bb60)] public void _OnRallyPointReborn(object arg) { var c=arg as Character;if(c==null||c.rootTile==null||!m_tileCastedStatus.ContainsKey(c.rootTile))return;foreach(var l in m_listeners)l.OnRefresh(c.rootTile); }
    [Rva(0xf8bdf0)] public void _OnTileOptionsChangedViaMode(object arg) { throw new NoImpl(0xf8bdf0); }
    [Rva(0xf89c10)] public int GetTileCastedTimes(Tile tile) { return tile!=null && m_tileCastedStatus.TryGetValue(tile,out var times)?times:-1; }
    [Rva(0xf890c0)] public bool CheckEnemyOnListenedTile(Enemy enemy) { throw new NoImpl(0xf890c0); }
    [Rva(0xf8a240)] public void RefreshTileStatus() { foreach(var pair in m_tileCastedStatus)foreach(var l in m_listeners)l.OnRefresh(pair.Key); }
    [Rva(0xf8a8f0)] public void SyncStatusFromOtherAbility(AttachListenerToTileAbility ability)
    {
        _ClearListeners();
        foreach (var pair in ability.m_tileCastedStatus)
        {
            m_tileCastedStatus.Add(pair.Key, pair.Value);
            foreach (var listener in m_listeners)
            {
                pair.Key.AddListener(listener);
                listener.AddTile(pair.Key);
            }
            if (m_attachDuration > FP.Zero)
            {
                var timer = new PeriodicTimer();
                timer.Reset(m_attachDuration, true);
                m_tileTimers.Add(pair.Key, timer);
            }
        }
    }
    [Rva(0xf8a410)] public void RemoveTileListener(Tile tile) { if(tile==null)return;m_tileEndEffectKeyWhenClear.TryGetValue(tile,out var key);if(m_tileCastedStatus.ContainsKey(tile)){foreach(var l in m_listeners){l.RemoveTile(tile);tile.RemoveListener(l);}m_tileCastedStatus.Remove(tile);}m_tileTimers.Remove(tile);if(m_castedTileEffect.ContainsKey(tile)){if(!string.IsNullOrEmpty(key))BattleController.instance.CreateEffect(key,tile,owner,1f);m_castedTileEffect[tile].Release();m_castedTileEffect.Remove(tile);m_tileEndEffectKeyWhenClear.Remove(tile);}if(m_tileEndAudioSignalWhenClear.Remove(tile,out var audio))BattleController.PlayAudioAtPos("ON_CUSTOM_TRIGGER",audio,tile.worldPosition,owner); }
    [Rva(0xf8c160)] public AttachListenerToTileAbility() { throw new NoImpl(0xf8c160); }

    public partial struct AttachEffectSetting
    {
        public string effectKey;
        public int castedTimeThreshold;
        public string audioSignal;
        public string endAudioSignal;
        public string startEffectKey;
        public string endEffectKey;

    }

    public abstract partial class AttachableTileListener : MonoBehaviour, ITileListener
    {
        public AttachListenerToTileAbility ability { get; set; }
        public Entity owner
        {
            [Rva(0xfa0ec0)] get { return ability.owner; }
        }
        [Rva(0xfa09d0)] public void Init(AttachListenerToTileAbility ability) { this.ability=ability; }
        [Rva(0xfa0960)] public virtual void DoSetData(Options options) { throw new NoImpl(0xfa0960); }
        [Rva(0xfa0b00)] public virtual void OnDetached() { }
        [Rva(0xfa0a80)] public virtual void OnCasted(Tile tile, int times) { throw new NoImpl(0xfa0a80); }
        [Rva(0xfa0c80)] public virtual void OnRefresh(Tile tile) { throw new NoImpl(0xfa0c80); }
        [Rva(0xfa0900)] public virtual void AddTile(Tile tile) { return; }
        [Rva(0xfa0da0)] public virtual void RemoveTile(Tile tile) { return; }
        [Rva(0xfa0c20)] public virtual void OnLocatedCharacterUpdate(Character character) {  }
        [Rva(0xfa0b60)] public virtual void OnEntityEnter(Entity entity) { return; }
        [Rva(0xfa0bc0)] public virtual void OnEntityLeave(Entity entity) { return; }
        [Rva(0xfa0ce0)] public virtual void OnUnitReborn(Entity entity) { OnEntityLeave(entity);OnEntityEnter(entity); }
        [Rva(0xfa0e00)] public AttachableTileListener() { throw new NoImpl(0xfa0e00); }
    }
}
