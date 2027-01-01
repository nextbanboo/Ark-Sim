using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SkillProgressHooker : SkillDataProvider, IBuffSource
{
    public BuffData _restoreSkillBuff;
    public BuffData _endSkillBuff;
    public string _inherateProgressFromSharedBlackboardBBKey;
    public string _skillProgressBBKey;
    public string _skillDurationBBKey;
    public string _respawnBBKey;
    public string _respawnInPlaceBBKey;
    public List<Blackboard.DataPair> _resetBlackboard;
    public List<Blackboard.DataPair> _addRespawnBlackboard;
    public List<Blackboard.DataPair> _removeRespawnBlackboard;
    public bool m_useTimerSkillProgress;
    public bool m_useCachedSkillProgress;
    public PeriodicTimer m_timer;
    public FP m_timerSkillProgress;
    public FP m_cachedSkillProgress;

    public override bool hookProgress
    {
        [Rva(0x9dc750)] get { return m_useCachedSkillProgress || m_useTimerSkillProgress; }
    }
    public override FP remainingProgress
    {
        [Rva(0x9dc8d0)] get { return m_useCachedSkillProgress ? m_cachedSkillProgress : (FP)1 - m_timer.progress; }
    }
    public override bool isAffecting
    {
        [Rva(0x9dc7c0)] get { return hookProgress && MathUtil.GT(m_useCachedSkillProgress ? m_cachedSkillProgress : m_timer.m_remainingTime, (FP)0); }
    }
    [Rva(0x9db090)] public virtual void LockSkillProgress(FP cachedProgress) { m_cachedSkillProgress = cachedProgress; m_useCachedSkillProgress = true; }
    [Rva(0x9dbc40)] public virtual void UnlockSkillProgress() { m_useCachedSkillProgress = false; }
    [Rva(0x9db890)] public virtual bool RestoreSkillProgress() { owner.sharedData.blackboard.TryGetBool(_inherateProgressFromSharedBlackboardBBKey, out m_useTimerSkillProgress);
        if (!m_useTimerSkillProgress || !skill.blackboard.TryGetFloat(_skillDurationBBKey, out var duration))
            return false;
        m_timer.Reset((FP)duration, false);
        owner.sharedData.blackboard.TryGetFP(_skillProgressBBKey, out m_timerSkillProgress);
        m_timer.SetProgress((FP)1 - m_timerSkillProgress);
        if (skill.owner != null)
            skill.owner.AddBuff(_restoreSkillBuff, skill.owner, skill.ability, blackboard, null, null, null);
        if (owner != null)
            _ResetSharedData(owner.sharedData.blackboard);
        return true; }
    [Rva(0x9db110)] public override void OnOwnerFinish(Entity.FinishReason reason) { m_useTimerSkillProgress = false;
        m_useCachedSkillProgress = false;
        if (owner == null || owner.sharedData == null || owner.sharedData.blackboard == null)
            return;
        if (reason != (Entity.FinishReason)0xb)
            _ResetSharedData(owner.sharedData.blackboard);
        else if (owner.sharedData.blackboard.TryGetBool(_respawnInPlaceBBKey, out var inPlace) && inPlace)
            _AddDynamicBuffTileExcludeCharacter(owner);
        else
            _RemoveDynamicBuffTileExcludeCharacter(owner); }
    [Rva(0x9db590)] public override void OnSkillEnd() { m_useTimerSkillProgress=false;m_useCachedSkillProgress=false; }
    [Rva(0x9db5f0)] public override void OnSkillStart() { m_useTimerSkillProgress=false;m_useCachedSkillProgress=false;m_timerSkillProgress=FP.Zero;m_timer.m_periodTime=TSMath.Max(FP.Zero,skill.remainingTime);m_timer.m_remainingTime=FP.Zero; }
    [Rva(0x9db760)] public override void OnTick(FP deltaTime) { if(m_useTimerSkillProgress && m_timer.isValid && m_timer.Update(deltaTime)){m_timer.MarkInvalid();_InterruptOrNot();} }
    [Rva(0x9dbe80)] public void _InterruptOrNot() { throw new NoImpl(0x9dbe80); }
    [Rva(0x9dc3e0)] public void _ResetSharedData(Blackboard blackboard) { blackboard.Assign(_respawnBBKey, 0f); blackboard.Assign(_respawnInPlaceBBKey, 0f); blackboard.Assign(_skillProgressBBKey, 0f); blackboard.Assign(_inherateProgressFromSharedBlackboardBBKey, 0f); if (_resetBlackboard != null && _resetBlackboard.Count > 0) blackboard.Assign(_resetBlackboard); }
    [Rva(0x9dbd10)] public void _AddDynamicBuffTileExcludeCharacter(Character character) { if (_addRespawnBlackboard != null && _addRespawnBlackboard.Count > 0) character.sharedData.blackboard.Assign(_addRespawnBlackboard); var t = character.rootTile.gameObject.GetComponent<ResetTileWhenCharacterLeave>(); if (t != null) t.AddExcludeCharacter(character); }
    [Rva(0x9dc270)] public void _RemoveDynamicBuffTileExcludeCharacter(Character character) { if (_removeRespawnBlackboard != null && _removeRespawnBlackboard.Count > 0) character.sharedData.blackboard.Assign(_removeRespawnBlackboard); var t = character.rootTile.gameObject.GetComponent<ResetTileWhenCharacterLeave>(); if (t != null) t.RemoveExcludeCharacter(character); }
    [Rva(0x9dafd0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x9dafd0); }
    [Rva(0x9dc4d0)] public SkillProgressHooker() { throw new NoImpl(0x9dc4d0); }
}
