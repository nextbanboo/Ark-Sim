using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class GlobalBuff : MonoBehaviour, IBuffSource, IEffectSource, IReusableObject, Torappu.ObjectPool.IReusable, IPtrObject
{
    public string _key;
    public TargetOptions _options;
    public BuffData[] _buffs;
    public string _overrideCameraEffect;
    public DeckBuff[] _deckBuffs;
    public SideTypeIndex _sourceType;
    public GlobalBuffExtraValidatorDelegate m_extraValidator;
    public int m_layerMask;
    public string m_overrideCameraEffect;
    public int m_buffAddLimitedTimes;
    public Dictionary<string, int> m_cachedAddedUnits;
    public bool m_checkExtraProfession;
    public SideTypeIndex m_sourceType;
    public TargetOptions m_options;
    public IGlobalBuffSource m_source;
    public Dictionary<ObjectPtr<Entity>, List<uint>> m_targetMap;
    public Blackboard blackboard;
    public static uint s_globalCounter;

    public string overrideCameraEffect
    {
        [Rva(0x78d810)] get { throw new NoImpl(0x78d810); }
    }
    public bool hasDeckBuffs
    {
        [Rva(0x78d670)] get { throw new NoImpl(0x78d670); }
    }
    public string key
    {
        [Rva(0x78d7b0)] get { return _key; }
    }
    public bool hasKey
    {
        [Rva(0x78d6f0)] get { throw new NoImpl(0x78d6f0); }
    }
    public virtual bool validTargetMap
    {
        [Rva(0x78d890)] get { return true; }
    }
    public uint instanceUid { get; set; }
    [Rva(0x78b9b0)] public bool IsTargetSide(SideType targetSide, SideType runtimeTargetSide) { throw new NoImpl(0x78b9b0); }
    [Rva(0x78b4c0)] public virtual void OnTick(FP deltaTime) { }
    [Rva(0x78b7f0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x78b7f0); }
    [Rva(0x78b940)] public virtual void GatherEffects(List<string> effects) { throw new NoImpl(0x78b940); }
    [Rva(0x78bc20)] public virtual void OnInit(LevelData.GlobalBuffData data) { throw new NoImpl(0x78bc20); }
    [Rva(0x78c530)] public virtual void TryAddBuff(Unit unit, bool isInit) { if (_buffs == null) return;
        if (!_VerifyTarget(unit)) return;
        if (m_extraValidator != null && !m_extraValidator(unit, blackboard)) return;
        if (m_buffAddLimitedTimes >= 1 && m_cachedAddedUnits.TryGetValue(unit.id, out var added) && added >= m_buffAddLimitedTimes) return;
        for (int i = 0; i < _buffs.Length; i++)
        {
            bool ownerAsSource = false;
            if (blackboard != null) blackboard.TryGetBool("set_owner_as_source", out ownerAsSource);
            var buff = unit.AddBuff(_buffs[i], ownerAsSource ? unit : null, null, blackboard, null, null, null);
            if (buff == null) continue;
            ObjectPtr<Entity> ptr = unit;
            if (m_targetMap.TryGetValue(ptr, out var uids)) uids.Add(buff.instanceUid);
            else m_targetMap.Add(ptr, new List<uint> { buff.instanceUid });
        }
        if (m_buffAddLimitedTimes >= 1) m_cachedAddedUnits[unit.id] = m_cachedAddedUnits.TryGetValue(unit.id, out var times) ? times + 1 : 1; }
    [Rva(0x78cc90)] public virtual void TryRemoveBuff(Unit unit, bool isInit, bool ignoreVerify) { {
        ObjectPtr<Entity> ptr = unit;
        if (validTargetMap ? !m_targetMap.ContainsKey(ptr) : _buffs == null || _buffs.Length == 0) return;
        if (!ignoreVerify && !_VerifyTarget(unit)) return;
        if (m_extraValidator != null && !m_extraValidator(unit, blackboard)) return;
        if (m_buffAddLimitedTimes > 0 && !(m_cachedAddedUnits.TryGetValue(unit.id, out var cnt) && cnt > 0)) return;
        if (validTargetMap) unit.buffContainer.RemoveBuffs(m_targetMap[ptr]);
        else foreach (var b in _buffs) unit.RemoveOneBuffByKey(b.buffKey, false);
        m_targetMap.Remove(ptr);
        if (m_buffAddLimitedTimes > 0) m_cachedAddedUnits[unit.id]--;
    } }
    [Rva(0x78c1e0)] public virtual void OnRemoved() { throw new NoImpl(0x78c1e0); }
    [Rva(0x78cab0)] public void TryGetDeckBuff(Unit unit, ref List<DeckBuff> deckBuffs, ref List<Blackboard> blackboards) { throw new NoImpl(0x78cab0); }
    [Rva(0x78bac0)] public void ModifyBlackboard(string blackboardKey, FP value) { throw new NoImpl(0x78bac0); }
    [Rva(0x78d280)] public bool _VerifyBuffAddTimes(Unit unit) { throw new NoImpl(0x78d280); }
    [Rva(0x78d3b0)] public bool _VerifyBuffExist(Unit unit) { throw new NoImpl(0x78d3b0); }
    [Rva(0x78d110)] public void _FetchDataFromPrefab() { throw new NoImpl(0x78d110); }
    [Rva(0x78d1d0)] public void _OverrideByExtraData(LevelData.GlobalBuffData.ExtraRuntimeData extraData) { throw new NoImpl(0x78d1d0); }
    [Rva(0x78d4e0)] public virtual bool _VerifyTarget(Unit unit) { return m_options.VerifyTargetWithPlayerSide(unit, m_checkExtraProfession); }
    [Rva(0x78c4d0)] public virtual void OnReset() { }
    [Rva(0x78bb60)] public void OnAllocate() { throw new NoImpl(0x78bb60); }
    [Rva(0x78c130)] public void OnRecycle() { throw new NoImpl(0x78c130); }
    [Rva(0x78d560)] public GlobalBuff() { throw new NoImpl(0x78d560); }

    public delegate bool GlobalBuffExtraValidatorDelegate(Unit unit, Blackboard blackboard);
}
