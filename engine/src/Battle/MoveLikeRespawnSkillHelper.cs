using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class MoveLikeRespawnSkillHelper
{
    public bool m_isCharacterRespawn;
    public bool m_isCharacterRestore;
    public bool m_isRestoreAbilityCasting;
    public Torappu.PeriodicTimer m_timer;
    public Torappu.Battle.MoveLikeRespawnSkillHelper.Config m_config;
    public Torappu.Battle.Character m_restoreFlagAppliedOwner;
    public Torappu.Battle.MoveLikeRespawnSkillHelper.AbnormalFlagModifier m_restoreAbnormalModifier;

    [Rva(0x9ead10)] public Torappu.FP _GetDurationTimerProgressToSave() { return m_isCharacterRespawn && m_timer.isValid ? m_timer.progress : (FP)0; }
    [Rva(0x9eadc0)] public void _KeepCurrentBuildTileReserved(Torappu.Battle.Character character) { if (!CollectionExtensions.IsNullOrEmpty(buildTileState.keepTileOnRespawnBlackboard)) character.sharedData.blackboard.Assign(buildTileState.keepTileOnRespawnBlackboard); var r = character.rootTile.gameObject.GetComponent<ResetTileWhenCharacterLeave>(); if (r != null) r.AddExcludeCharacter(character); }
    [Rva(0x9eb370)] public void _ReleaseReservedBuildTile(Torappu.Battle.Character character) { if (!CollectionExtensions.IsNullOrEmpty(buildTileState.releaseTileOnRestoreBlackboard)) character.sharedData.blackboard.Assign(buildTileState.releaseTileOnRestoreBlackboard); var r = character.rootTile.gameObject.GetComponent<ResetTileWhenCharacterLeave>(); if (r != null) r.RemoveExcludeCharacter(character); }
    [Rva(0x9eafa0)] public bool _NeedsOffTileRestore() { sharedBlackboard.TryGetInt(keys.originalTileCol, out int col); sharedBlackboard.TryGetInt(keys.originalTileRow, out int row); var g = new GridPosition(row, col); if (owner.rootTile == null) return true; return owner.rootTile.gridPosition != g; }
    [Rva(0x9eb630)] public bool _TryCastRestoreAbility() { if (m_config.restoreAbility == null || !m_config.restoreAbility.isAttached) return false; _AddRestoreAbnormalFlags(); m_isRestoreAbilityCasting = true; if (m_config.restoreAbility.CastDirectly(_OnRestoreAbilityCastEnd, true)) return true; m_isRestoreAbilityCasting = false; _RemoveRestoreAbnormalFlags(); return false; }
    [Rva(0x9eb2a0)] public void _OnRestoreAbilityCastEnd(Torappu.Battle.Ability ability, Torappu.Battle.Ability.FinishReason reason, bool resetCd) { m_isRestoreAbilityCasting = false; _RemoveRestoreAbnormalFlags(); if ((int)reason == 0 && _ExecuteRestoreRespawn()) return; var o = owner; if ((object)o != null) o.Suicide(false, false); }
    [Rva(0x9ea5d0)] public void _AddRestoreAbnormalFlags() { if (m_config.restoreAbnormalFlagMask == 0 || owner == null || owner.attributes == null) return; m_restoreAbnormalModifier.mask = m_config.restoreAbnormalFlagMask; owner.attributes.AddModifier(m_restoreAbnormalModifier); m_restoreFlagAppliedOwner = owner; }
    [Rva(0x9eb550)] public void _RemoveRestoreAbnormalFlags() { if (m_restoreFlagAppliedOwner == null) return; if (m_restoreFlagAppliedOwner.attributes != null) m_restoreFlagAppliedOwner.attributes.RemoveModifier(m_restoreAbnormalModifier); m_restoreFlagAppliedOwner = null; }
    [Rva(0x9e8600)] public void AssignRespawnSharedData() { var bb = m_config.owner.sharedData.blackboard; if (!string.IsNullOrEmpty(keys.originHPRatio)) bb.Assign(keys.originHPRatio, owner.hpRatio); if (!string.IsNullOrEmpty(keys.isInMoveLikeRespawn)) bb.Assign(keys.isInMoveLikeRespawn, 1f); if (!usePersistedAmmoRemainingCount && !string.IsNullOrEmpty(keys.skillProgress)) bb.Assign(keys.skillProgress, _GetDurationTimerProgressToSave()); }
    [Rva(0x9e8940)] public void ClearPersistedAmmoRemainingCount() { if (!string.IsNullOrEmpty(keys.remainingAmmoCount)) sharedBlackboard.RemoveKey(keys.remainingAmmoCount); }
    [Rva(0x9e93d0)] public static void RemoveRespawnBlackboardKeys(Torappu.Blackboard sharedBlackboard, List<string> respawnBlackboardKeys) { int n = CollectionExtensions.SafeCount(respawnBlackboardKeys); for (int i = 0; i < n; i++) sharedBlackboard.RemoveKey(respawnBlackboardKeys[i]); }
    [Rva(0x9e9c00)] public void SyncRespawnedHp() { if (string.IsNullOrEmpty(keys.originHPRatio) || !sharedBlackboard.TryGetFP(keys.originHPRatio, out FP v)) return; var m = Modifier.NewHp((v - owner.hpRatio) * owner.maxHp, owner, owner); m.SetSharedFlag(Modifier.SharedFlagIndex.SKIP_MODIFIER_EVENT); owner.ApplyModifier(ref m, true); }
    [Rva(0x9e9f00)] public void SyncRespawnedSp(float targetRatio) { var v = ((FP)targetRatio - owner.spRatio) * (FP)owner.maxSp; var m = Modifier.NewSp(v, owner, owner); m.SetSharedFlag(Modifier.SharedFlagIndex.SKIP_MODIFIER_EVENT); m.SetSharedFlag(Modifier.SharedFlagIndex.FORCE_NOT_TO_DISPLAY_SP); owner.ApplyModifier(ref m, true); }
    [Rva(0x9e8c20)] public void Init(Torappu.Battle.MoveLikeRespawnSkillHelper.Config config) { m_config = config; }
    [Rva(0x9e8f30)] public void LoadRespawnStateFromSharedBlackboard() { m_isCharacterRespawn = false; if (m_config.skillAbility != null) m_timer.Reset(m_config.skillAbility.cooldown, true); if ((int)owner.sharedData.lastFinishReason == 0) ResetRespawnSharedBlackboard(); if (sharedBlackboard.TryGetBool(keys.isInMoveLikeRespawn, out m_isCharacterRespawn) && m_isCharacterRespawn) { if (m_config.allowBuildOnNoneBuildableType) sharedBlackboard.Assign("allow_build_type_include_none_by_ability", 0f); if (!usePersistedAmmoRemainingCount && sharedBlackboard.TryGetFP(keys.skillProgress, out FP p)) m_timer.SetProgress(p); } sharedBlackboard.TryGetBool(keys.restoredToOriginalTile, out m_isCharacterRestore); }
    [Rva(0x9ea4d0)] public bool UpdateTimer(Torappu.FP deltaTime, System.Action onTimeout) { if (!m_isCharacterRespawn || !m_timer.isValid || !m_timer.Update(deltaTime)) return false; m_timer.MarkInvalid(); if (onTimeout != null) onTimeout(); return true; }
    [Rva(0x9ea2e0)] public bool TryRecordOriginalDeploymentTileOrSetRespawned(bool clearRespawnFlagOnRespawnBorn) { if (!m_isCharacterRespawn) { if (!sharedBlackboard.TryGetInt(keys.originalTileRow, out int row) || row == -1) { sharedBlackboard.Assign(keys.originalTileRow, (float)owner.row); sharedBlackboard.Assign(keys.originalTileCol, (float)owner.col); } return true; } if (clearRespawnFlagOnRespawnBorn) sharedBlackboard.Assign(keys.isInMoveLikeRespawn, 0f); return false; }
    [Rva(0x9e9290)] public void RecordDir() { if (m_isCharacterRespawn) return; if (!sharedBlackboard.TryGetInt(keys.originalTileDir, out int d) || d == -1) sharedBlackboard.Assign(keys.originalTileDir, (float)(int)owner.direction); }
    [Rva(0x9e94c0)] public void ResetRespawnSharedBlackboard() { sharedBlackboard.Assign(keys.respawnTargetRow, -1f); sharedBlackboard.Assign(keys.respawnTargetCol, -1f); sharedBlackboard.Assign(keys.originalTileDir, -1f); sharedBlackboard.Assign(keys.skillProgress, 0f); sharedBlackboard.Assign(keys.isInMoveLikeRespawn, 0f); sharedBlackboard.Assign(keys.restoredToOriginalTile, 0f); sharedBlackboard.Assign(keys.originalTileCol, -1f); sharedBlackboard.Assign(keys.originalTileRow, -1f); sharedBlackboard.Assign(keys.allowBuildTypeIncludeNoneByAbility, 0f); if (!CollectionExtensions.IsNullOrEmpty(buildTileState.resetBlackboard)) sharedBlackboard.Assign(buildTileState.resetBlackboard); ClearPersistedAmmoRemainingCount(); }
    [Rva(0x9e8a40)] public void HandleOwnerFinish(Torappu.Battle.Entity.FinishReason reason) { if (owner.isDummy) return; if (reason != Entity.FinishReason.MOVE_LIKE_RESPAWN_SELF) { _RemoveRestoreAbnormalFlags(); m_isRestoreAbilityCasting = false; KillPlaceholderTokens(); ClearPersistedAmmoRemainingCount(); ResetRespawnSharedBlackboard(); return; } if (sharedBlackboard.TryGetBool(keys.restoredToOriginalTile, out bool a) && a) { bool ok = sharedBlackboard.TryGetBool(keys.respawnedInPlace, out bool b); if (!(b & ok)) { _ReleaseReservedBuildTile(owner); return; } } _KeepCurrentBuildTileReserved(owner); }
    [Rva(0x9e9a80)] public void RestoreToOriginalDeploymentTile() { if (m_isRestoreAbilityCasting) return; if (_NeedsOffTileRestore()) { if (_TryCastRestoreAbility() || _ExecuteRestoreRespawn()) return; var o = owner; if ((object)o != null) o.Suicide(false, false); return; } m_isCharacterRespawn = false; sharedBlackboard.Assign(keys.isInMoveLikeRespawn, 0f); owner.skill.InterruptIfNot(); owner.graphicFollow.ReleaseAll(); }
    [Rva(0x9ea720)] public bool _ExecuteRestoreRespawn() { if (!owner.isAlive) return false; m_isCharacterRespawn = false; sharedBlackboard.Assign(keys.isInMoveLikeRespawn, 0f); if (!sharedBlackboard.TryGetInt(keys.originalTileRow, out int row) || !sharedBlackboard.TryGetInt(keys.originalTileCol, out int col) || row < 0 || col < 0) return false; var g = new GridPosition(row, col); if (owner.rootTile != null && owner.rootTile.gridPosition == g) return false; if (!Map.instance.TryGetTile(g, out var tile) || tile == null) return false; var c = tile.GetCharacter(); if (c == null || m_config.isTokenValidToRestoreRespawn == null || !m_config.isTokenValidToRestoreRespawn(c)) return false; var dir = owner.direction; if (sharedBlackboard.TryGetInt(keys.originalTileDir, out int d) && d != -1) dir = (SharedConsts.Direction)d; ResetRespawnSharedBlackboard(); sharedBlackboard.Assign(keys.restoredToOriginalTile, 1f); KillPlaceholderTokens(); if (!string.IsNullOrEmpty(keys.originHPRatio)) sharedBlackboard.Assign(keys.originHPRatio, owner.hpRatio); bool done = owner.MoveLikeRespawnSelf(tile, dir, out var now, false, owner.playerSide, true, false); if (now != null) now.graphicFollow.ReleaseAll(); return done; }
    [Rva(0x9e8ca0)] public void KillPlaceholderTokens() { using (GenericListPool<Entity>.Get(out var list)) { owner.FetchTokenOrHost(128, list, null); int n = CollectionExtensions.SafeCount(list); for (int i = 0; i < n; i++) { var c = list[i] as Character; _ReleaseReservedBuildTile(c); if ((object)c != null) c.Suicide(false, true); } } }
    [Rva(0x9eb8e0)] public MoveLikeRespawnSkillHelper() { throw new NoImpl(0x9eb8e0); }
    public Torappu.Battle.Character owner { [Rva(0x9ebbd0)] get { return m_config.owner; } }
    public Torappu.Blackboard sharedBlackboard { [Rva(0x9ebc40)] get { return m_config.owner.sharedData.blackboard; } }
    public Torappu.Battle.MoveLikeRespawnSkillHelper.BlackboardKeys keys { [Rva(0x9ebb60)] get { return m_config.blackboardKeys; } }
    public Torappu.Battle.MoveLikeRespawnSkillHelper.BuildTileState buildTileState { [Rva(0x9eb9d0)] get { return m_config.buildTileState; } }
    public bool usePersistedAmmoRemainingCount { [Rva(0x9ebd00)] get { return !string.IsNullOrEmpty(keys.remainingAmmoCount); } }
    public bool isCharacterRespawn { [Rva(0x9eba40)] get { return m_isCharacterRespawn; } }
    public bool isCharacterRestore { [Rva(0x9ebaa0)] get { return m_isCharacterRestore; } }
    public bool isRestoreAbilityCasting { [Rva(0x9ebb00)] get { return m_isRestoreAbilityCasting; } }

    public sealed partial class AbnormalFlagModifier : Torappu.Battle.Attributes.IAttributesModifier, Torappu.Battle.Attributes.IAttributesDataProvider<Torappu.AttributeType>
    {
        public long mask;
        public long immuneMask;
        public long comboImmuneMask;

        [Rva(0x9dcbc0)] public bool GetValue(Torappu.AttributeType attributeType, out Torappu.FP addition, out Torappu.FP multiplier, out Torappu.FP finalAddition, out Torappu.FP finalScaler) { addition = multiplier = finalAddition = finalScaler = (FP)0; return false; }
        [Rva(0x52acc0)] public AbnormalFlagModifier() { throw new NoImpl(0x52acc0); }
        public long attributeMask { [Rva(0x6b69e0)] get { return 0; } }
        public long abnormalFlagMask { [Rva(0x52e660)] get { return mask; } }
        public long abnormalImmuneMask { [Rva(0x523c50)] get { return immuneMask; } }
        public long abnormalAntiMask { [Rva(0x6b69e0)] get { return 0; } }
        public long abnormalComboMask { [Rva(0x6b69e0)] get { return 0; } }
        public long abnormalComboImmuneMask { [Rva(0x523c40)] get { return comboImmuneMask; } }
    }

    public sealed partial class Config
    {
        public Torappu.Battle.Character owner;
        public Torappu.Battle.BasicSkill skill;
        public Torappu.Battle.Ability skillAbility;
        public Torappu.Battle.Ability restoreAbility;
        public long restoreAbnormalFlagMask;
        public Torappu.Battle.MoveLikeRespawnSkillHelper.BlackboardKeys blackboardKeys;
        public Torappu.Battle.MoveLikeRespawnSkillHelper.BuildTileState buildTileState;
        public Func<Torappu.Battle.Character,bool> isTokenValidToRestoreRespawn;
        public bool allowBuildOnNoneBuildableType;

        [Rva(0x52acc0)] public Config() { }
    }

    public sealed partial class BlackboardKeys
    {
        public string respawnTargetRow;
        public string respawnTargetCol;
        public string isInMoveLikeRespawn;
        public string restoredToOriginalTile;
        public string remainingAmmoCount;
        public string ammoMaxCount;
        public string skillProgress;
        public string originalTileRow;
        public string originalTileCol;
        public string originalTileDir;
        public string respawnedInPlace;
        public string originHPRatio;
        public string allowBuildTypeIncludeNoneByAbility;

        [Rva(0x52acc0)] public BlackboardKeys() { }
    }

    public sealed partial class BuildTileState
    {
        public List<Torappu.Blackboard.DataPair> resetBlackboard;
        public List<Torappu.Blackboard.DataPair> keepTileOnRespawnBlackboard;
        public List<Torappu.Blackboard.DataPair> releaseTileOnRestoreBlackboard;

        [Rva(0x52acc0)] public BuildTileState() { }
    }
}
