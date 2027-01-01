using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ToggleablePassiveBuffAbility : PassiveBuffAbility
{
    public Checker _checker;
    public BuffData[] _unmanagedBuffsWhenToggleOn;
    public bool _setToggleFalseOnDetached;
    public bool _isInverseToggle;
    public BuffData[] _buffsWhenToggleOff;
    public bool m_toggled;
    public FP m_nextActiveTime;
    public List<ObjectPtr<Buff>> m_toggleOffBuffs;

    public bool toggled
    {
        [Rva(0xffcbb0)] get { return m_toggled; }
        [Rva(0xffcc70)] set { throw new NoImpl(0xffcc70); }
    }
    public Checker checker
    {
        [Rva(0xffcae0)] get { if(_checker==null)_checker=GetComponent<Checker>();return _checker; }
    }
    public virtual BuffData[] unmanagedBuffsWhenToggleOn
    {
        [Rva(0xffcc10)] get { return _unmanagedBuffsWhenToggleOn; }
    }
    [Rva(0xffbc10)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);var current = checker; var data = blackboard; current.ability = this; current.LoadData(data); }
    [Rva(0xffbb20)] public override void DoAttach(Entity owner) {
        m_toggled = false;
        base.DoAttach(owner);
    }
    [Rva(0xffbba0)] public override void DoDetach()
    {
        base.DoDetach();
        _ClearToggleOffBuffs();
    }
    [Rva(0xffbdc0)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xffbdc0); }
    [Rva(0xffc1a0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);checker.OnTick(deltaTime); }
    [Rva(0xffb910)] public override void AddPassiveBuffs() {
        if (owner == null || !m_toggled || BattleController.fixedPlayTime < m_nextActiveTime) return;
        base.AddPassiveBuffs();
        var buffs = unmanagedBuffsWhenToggleOn;
        if (buffs != null)
            foreach (var data in buffs) owner.AddBuff(data, owner, this, blackboard, null, null, null);
    }
    [Rva(0xffbef0)] public override void OnAttached() {
        base.OnAttached();
        checker.OnAttached();
        bool initial = checker.CheckInitialToggled();
        m_nextActiveTime = initial ? BattleController.fixedPlayTime : BattleController.fixedPlayTime + (FP)checker.restoreDelay;
        _SetToggledInternal(initial, true);
    }
    [Rva(0xffc0e0)] public override void OnDetached() { base.OnDetached();if(_setToggleFalseOnDetached)_SetToggledInternal(false,true);checker.OnDetached(); }
    [Rva(0xffc260)] public virtual void OnToggleChanged(bool isToggled)
    {
        if (isToggled)
        {
            AddPassiveBuffs();
            _ClearToggleOffBuffs();
        }
        else
        {
            base.ClearPassiveBuffs();
            _AddToggleOffBuffs();
        }
    }
    [Rva(0xffc6b0)] public bool _SetToggledInternal(bool value, bool force) {
        bool next = _isInverseToggle ? !value : value;
        if (!force && m_toggled == next) return false;
        m_toggled = next;
        OnToggleChanged(next);
        m_nextActiveTime = BattleController.fixedPlayTime + (FP)checker.restoreDelay;
        return true;
    }
    [Rva(0xffc870)] public void _UpdateNextActiveTime() { throw new NoImpl(0xffc870); }
    [Rva(0xffc580)] public void _ClearToggleOffBuffs()
    {
        if (owner == null || CollectionExtensions.IsNullOrEmpty(m_toggleOffBuffs)) return;
        owner.RemoveBuffs(m_toggleOffBuffs);
        m_toggleOffBuffs.Clear();
    }
    [Rva(0xffc320)] public void _AddToggleOffBuffs() {
        if (owner == null || !CollectionExtensions.IsNullOrEmpty(m_toggleOffBuffs)) return;
        int count = _buffsWhenToggleOff?.Length ?? 0;
        for (int i = 0; i < count; i++)
        {
            var buff = owner.AddBuff(_buffsWhenToggleOff[i], owner, this, blackboard, null, null, null);
            m_toggleOffBuffs.Add(buff);
        }
    }
    [Rva(0xffc9a0)] public ToggleablePassiveBuffAbility() { throw new NoImpl(0xffc9a0); }

    public abstract partial class Checker : MonoBehaviour
    {
        public ToggleablePassiveBuffAbility ability { get; set; }
        public Entity owner
        {
            [Rva(0xfeefc0)] get { return ability.owner; }
        }
        public bool toggled
        {
            [Rva(0xfef070)] get { return ability.m_toggled; }
            [Rva(0xfef1d0)] set {
        ability._SetToggledInternal(value, false);
    }
        }
        public FP nextActiveTime
        {
            [Rva(0xfeef10)] get { return ability.m_nextActiveTime; }
        }
        public Blackboard blackboard
        {
            [Rva(0xfeee60)] get { return ability.blackboard; }
        }
        public virtual float restoreDelay
        {
            [Rva(0xfeac60)] get { return 0f; }
        }
        [Rva(0xfee9d0)] public void SetData(ToggleablePassiveBuffAbility ability, Blackboard blackboard) { throw new NoImpl(0xfee9d0); }
        public abstract bool CheckInitialToggled();
        public abstract void LoadData(Blackboard blackboard);
        [Rva(0xfe7930)] public virtual void OnAttached() { }
        [Rva(0xfe7990)] public virtual void OnDetached() { }
        [Rva(0xfe8030)] public virtual void OnTick(FP deltaTime) { return; }
        [Rva(0xfeeae0)] public bool SetToggledInternal(bool value, bool force) {
        return ability._SetToggledInternal(value, force);
    }
        [Rva(0xfeebd0)] public void UpdateNextActiveTime() { ability.m_nextActiveTime=BattleController.fixedPlayTime+(FP)ability.checker.restoreDelay; }
        [Rva(0xfeeda0)] public Checker() { throw new NoImpl(0xfeeda0); }
    }
}
