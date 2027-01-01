using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class UlpiaS3CastSkill : CastSkillWithSuspendable
{
    public Ability _restoreAbility;
    public bool _isManuallyDiscardable;
    public string _respawnPlaceTokenBuffKey;
    public string _respawnBBKey;
    public string _restoreBBKey;
    public string _skillProgressBBKey;
    public string _colBBKey;
    public string _rowBBKey;
    public string _locatedColBBKey;
    public string _locatedRowBBKey;
    public string _respawnInPlaceBBKey;
    public List<Blackboard.DataPair> _resetBlackboard;
    public List<Blackboard.DataPair> _addRespawnBlackboard;
    public List<Blackboard.DataPair> _removeRespawnBlackboard;
    public bool m_isCharacterResapwn;
    public FP m_respawnSkillProgress;
    public PeriodicTimer m_timer;

    public override FP remainingProgress
    {
        [Rva(0x9f3d40)] get { throw new NoImpl(0x9f3d40); }
    }
    public override bool isAffecting
    {
        [Rva(0x9f3cd0)] get { return m_isCharacterResapwn || base.isAffecting; }
    }
    [Rva(0x9f2720)] public override bool IsDiscardable() { return _isManuallyDiscardable && base.IsDiscardable(); }
    [Rva(0x9f23f0)] public override void AssignData(SkillData data, Character owner, Blackboard externalBlackboard, UnitDataFlowConfig.Delta modifier) { m_isCharacterResapwn=false;m_respawnSkillProgress=FP.Zero;if(ability!=null)m_timer.Reset(ability.cooldown,true);if((int)owner.sharedData.lastFinishReason==0)_ResetSharedData(owner.sharedData.blackboard);if(owner.sharedData.blackboard.TryGetBool(_respawnBBKey,out m_isCharacterResapwn) && m_isCharacterResapwn){owner.sharedData.blackboard.TryGetFP(_skillProgressBBKey,out m_respawnSkillProgress);m_timer.SetProgress(m_respawnSkillProgress);}base.AssignData(data,owner,externalBlackboard,modifier); }
    [Rva(0x9f2790)] public override void OnBorn() { if(owner==null)return;base.OnBorn();if(m_isCharacterResapwn)owner.sharedData.blackboard.Assign(_respawnBBKey,0f);else{if(owner.sharedData.blackboard.TryGetInt(_locatedRowBBKey,out int row) && row!=-1)return;owner.sharedData.blackboard.Assign(_locatedRowBBKey,(float)owner.row);owner.sharedData.blackboard.Assign(_locatedColBBKey,(float)owner.col);} }
    [Rva(0x9f26a0)] public override void InterruptIfNot() { base.InterruptIfNot(); if (!m_isCharacterResapwn) return; m_isCharacterResapwn = false; _RespawnToLocatedPos(); }
    [Rva(0x9f2de0)] public override bool UseSkill(PlayerSide operationSide) { if (!m_isCharacterResapwn) return base.UseSkill(operationSide); m_isCharacterResapwn = false; InterruptIfNot(); TriggerSpecialAudioSignal(); return _RespawnToLocatedPos(); }
    [Rva(0x9f2ce0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(m_isCharacterResapwn && m_timer.isValid && m_timer.Update(deltaTime)){m_timer.MarkInvalid();InterruptIfNot();} }
    [Rva(0x9f29c0)] public override void OnOwnerFinish(Entity.FinishReason reason) { if (!owner.isDummy)
        {
            if (reason != (Entity.FinishReason)0xb)
            {
                _KillToken();
                _ResetSharedData(owner.sharedData.blackboard);
            }
            else if (owner.sharedData.blackboard.TryGetBool(_restoreBBKey, out var restore) && restore && !(owner.sharedData.blackboard.TryGetBool(_respawnInPlaceBBKey, out var inPlace) && inPlace))
                _RemoveDynamicBuffTileExcludeCharacter(owner);
            else
                _AddDynamicBuffTileExcludeCharacter(owner);
        }
        base.OnOwnerFinish(reason); }
    [Rva(0x9f33d0)] public void _ResetSharedData(Blackboard blackboard) { blackboard.Assign(_rowBBKey,-1f);blackboard.Assign(_colBBKey,-1f);blackboard.Assign(_skillProgressBBKey,0f);blackboard.Assign(_respawnBBKey,0f);blackboard.Assign(_restoreBBKey,0f);blackboard.Assign(_locatedColBBKey,-1f);blackboard.Assign(_locatedRowBBKey,-1f);if(_resetBlackboard!=null && _resetBlackboard.Count>0)blackboard.Assign(_resetBlackboard); }
    [Rva(0x9f3530)] public bool _RespawnToLocatedPos() { owner.sharedData.blackboard.Assign(_respawnBBKey, 0f);
        var board = owner.sharedData.blackboard;
        if (board.TryGetInt(_locatedRowBBKey, out int row) && board.TryGetInt(_locatedColBBKey, out int col))
        {
            var pos = new GridPosition(row, col);
            bool back = owner.rootTile.gridPosition == pos;
            if (!back && Map.instance.TryGetTile(pos, out var tile))
            {
                var on = tile.GetCharacter();
                back = on != null && (on.tokenOrHostUid == owner.cardUid || !string.IsNullOrEmpty(_respawnPlaceTokenBuffKey) && on.ContainsBuff(_respawnPlaceTokenBuffKey));
            }
            if (back)
            {
                owner.sharedData.blackboard.Assign(_restoreBBKey, 1f);
                if (_restoreAbility != null && _restoreAbility.isAttached)
                {
                    _restoreAbility.CastDirectly(null, true);
                    return true;
                }
            }
        }
        owner.Suicide(true, true);
        return false; }
    [Rva(0x9f3020)] public void _KillToken() { {
        using (GenericListPool<Entity>.Get(out var tokens)) { owner.FetchTokenOrHost(128, tokens, null);
        for (int i = 0, n = tokens.Count; i < n; i++) { var c = tokens[i] as Character; _RemoveDynamicBuffTileExcludeCharacter(c); c.Suicide(false, true); } }
    } }
    [Rva(0x9f2eb0)] public void _AddDynamicBuffTileExcludeCharacter(Character character) { if (_addRespawnBlackboard != null && _addRespawnBlackboard.Count > 0) character.sharedData.blackboard.Assign(_addRespawnBlackboard); var t = character.rootTile.gameObject.GetComponent<ResetTileWhenCharacterLeave>(); if (t != null) t.AddExcludeCharacter(character); }
    [Rva(0x9f3260)] public void _RemoveDynamicBuffTileExcludeCharacter(Character character) { if (_removeRespawnBlackboard != null && _removeRespawnBlackboard.Count > 0) character.sharedData.blackboard.Assign(_removeRespawnBlackboard); var t = character.rootTile.gameObject.GetComponent<ResetTileWhenCharacterLeave>(); if (t != null) t.RemoveExcludeCharacter(character); }
    [Rva(0x9f3950)] public bool _TriggerAbility() { throw new NoImpl(0x9f3950); }
    [Rva(0x9f3a30)] public UlpiaS3CastSkill() { throw new NoImpl(0x9f3a30); }
}
