using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RebornTalent : Talent
{
    public int _maxRespawnCnt;
    public int _modeIndex;
    public bool _keepAlive;
    public BuffData[] _buffs;
    public string[] _effects;
    public bool _clearEffectsAfterReborn;
    public bool _useAbilityToHandle;
    public string _abilityName;
    public bool _finishHandleAbilityAfterReborn;
    public float _hpRechargeRatio;
    public List<string> _buffsRetainedWhenReborn;
    public bool _detachAbilityWhenReborn;
    public bool _rebornAfterWave;
    public int _rebornAfterWaveCnt;
    public string _validWhenContainsBuff;
    public List<AdvancedRebornData> _extraRebornDataPresets;
    public int m_maxRespawnCnt;
    public int m_respawnCnt;
    public int m_rebornAfterWaveCnt;
    public Unit.RebornData m_defaultRespawnData;
    public List<Unit.RebornData> m_respawnDataList;
    public ObjectPtr<Ability> m_handleAbility;

    public bool useAbilityToHandle
    {
        [Rva(0xa06ca0)] get { throw new NoImpl(0xa06ca0); }
    }
    public bool needPlayEffectWhenReborn
    {
        [Rva(0xa06c00)] get { throw new NoImpl(0xa06c00); }
    }
    [Rva(0xa06000)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xa06000); }
    [Rva(0xa061f0)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xa061f0); }
    [Rva(0xa05440)] public override void AssignData(TalentData data, Unit owner, UnitDataFlowConfig.Delta modifier) { throw new NoImpl(0xa05440); }
    [Rva(0xa05d00)] public override void DoAttach() { throw new NoImpl(0xa05d00); }
    [Rva(0xa05e80)] public override void DoDetach() { base.DoDetach();owner.eventPool.Remove(Entity.Event.ON_REBORN_AFTER_FAKE_DEATH,_OnRebornAfterFakeDeath);owner.eventPool.Remove(Entity.Event.ON_AFTER_REBORN,_OnAfterReborn); }
    [Rva(0xa05b10)] public override bool CheckReborn(out Unit.RebornData respawnData) { throw new NoImpl(0xa05b10); }
    [Rva(0xa063d0)] public void ModifyHpRatio(FP hpRatio) { throw new NoImpl(0xa063d0); }
    [Rva(0xa065c0)] public void OverrideRespawnCount(int count) { throw new NoImpl(0xa065c0); }
    [Rva(0xa06650)] public bool TryGetRebornData(int respawnIdx, out Unit.RebornData data) { throw new NoImpl(0xa06650); }
    [Rva(0xa068c0)] public void _OnRebornAfterFakeDeath(object arg) { throw new NoImpl(0xa068c0); }
    [Rva(0xa067c0)] public void _OnAfterReborn(object arg) { throw new NoImpl(0xa067c0); }
    [Rva(0xa06b80)] public RebornTalent() { throw new NoImpl(0xa06b80); }

    public partial struct AdvancedRebornData
    {
        public int modeIndex;
        public bool keepAlive;
        public BuffData[] buffs;
        public string[] effects;
        public string handleAbilityName;
        public float hpRechargeRatio;
        public bool useMinHpRatio;
        public List<string> buffsRetainedWhenReborn;
        public bool clearEffectsAfterReborn;
        public bool rebornAfterWave;
        public int rebornAfterWaveCnt;
        public string durationKey;

    }
}
