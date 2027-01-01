using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithHostOrTokenRange : Torappu.Battle.SecondaryFilterAdvancedSelector
{
    public bool _fetchHost;
    public bool _onlyBlockedTargets;
    public bool _withoutSecondaryFilter;
    public bool _showRangeInDisplay;
    public bool _onlyHostOrTokenRangeEffectIfExist;
    public bool _alwaysIncludeMyTile;
    public Torappu.Battle.Range _myTileRange;
    public List<Torappu.Battle.Entity> m_entities;
    public List<Torappu.Battle.Entity> m_extraTargets;
    public List<Torappu.Battle.Entity> m_displayEntities;

    public Torappu.Battle.Character character { get; set; }
    [Rva(0xa2d500)] public override void Reset(Torappu.Battle.Entity owner, Torappu.Battle.Ability ability, Func<Torappu.Battle.Entity,bool> validator) { { base.Reset(owner, ability, validator); m_entities.Clear(); m_extraTargets.Clear(); m_displayEntities.Clear(); character = owner as Character; if (_myTileRange != null) _myTileRange.Reset(default, null); } }
    [Rva(0xa2ce60)] public override Torappu.ReusableList<Torappu.Battle.Entity> DoFindTargets_DISPOSE(Vector2 pos) { { bool has = false; if (character != null) { DoFindTargetsInHostOrTokenRange(); has = _HasAliveCharacter(m_entities); } var list = !(_onlyHostOrTokenRangeEffectIfExist && has) ? m_range.FindTargets_DISPOSE(pos, m_targetOptions, validateTargetFunc) : BattleController.AllocateEntityList_DISPOSE(); if (has) foreach (var e in m_extraTargets) if (!list.Contains(e)) list.Add(e); if (_alwaysIncludeMyTile && has) _AppendMyTileTargets(list); OnPostFilter(list); return list; } }
    [Rva(0xa2d930)] public void _AppendMyTileTargets(Torappu.ReusableList<Torappu.Battle.Entity> candidates) { { var blocked = character.blockedEnemies; for (int i = 0; i < blocked.Count; i++) { var e = blocked[i]; if (e != null && ValidateTarget(e) && _ValidateWithTargetFree(e) && !candidates.Contains(e)) candidates.Add(e); } if (_myTileRange != null) using (var found = _myTileRange.FindTargets_DISPOSE(character.mapPosition, m_targetOptions, validateTargetFunc)) for (int i = 0; i < found.Count; i++) if (!candidates.Contains(found[i])) candidates.Add(found[i]); } }
    [Rva(0xa2e4f0)] public bool _HasAliveCharacter(List<Torappu.Battle.Entity> buffer) { { for (int i = 0; i < buffer.Count; i++) { var c = buffer[i] as Character; if (c != null && c.alive) return true; } return false; } }
    [Rva(0xa2d2e0)] public override void OnPostFilter(List<Torappu.Battle.Entity> candidates) { { if (!_withoutSecondaryFilter) { base.OnPostFilter(candidates); return; } FilterUtil.Filter(candidates, owner, 128, _postFilter); if (_sortByTauntAtLast) CollectionExtensions.StableBubbleSort(candidates, (a, b) => -a.tauntLevel.CompareTo(b.tauntLevel), -1); CollectionExtensions.Shrink(candidates, maxTargetNum); } }
    [Rva(0xa2c880)] public virtual void DoFindTargetsInHostOrTokenRange() { { _FetchHostOrTokens(m_entities); m_extraTargets.Clear(); foreach (var e in m_entities) { var c = e as Character; if (c == null || !c.alive) continue; if (!_onlyBlockedTargets) { var rs = c.GetSpecialModeAttack(c.currentModeIndex).selector as RangeSelector; if (rs == null || rs.range == null) continue; using (var found = rs.range.FindTargets_DISPOSE(c.mapPosition, targetOptions, validateTargetFunc)) m_extraTargets.AddRange(found); } else { for (int i = 0; i < c.blockedEnemies.Count; i++) { var en = c.blockedEnemies[i]; if (ValidateTarget(en) && _ValidateWithTargetFree(en)) m_extraTargets.Add(en); } } } } }
    [Rva(0xa2c6d0)] public override bool CheckTargetIn(Torappu.Battle.ILocatable target) { throw new NoImpl(0xa2c6d0); }
    [Rva(0xa2e110)] public bool _CheckInMyTileRange(Torappu.Battle.ILocatable target) { throw new NoImpl(0xa2e110); }
    [Rva(0xa2e310)] public void _FetchHostOrTokens(List<Torappu.Battle.Entity> buffer) { { if (!_fetchHost) { buffer.Clear(); character.FetchTokenOrHost(128, buffer, null); return; } if (!CollectionExtensions.IsNullOrEmpty(buffer)) return; var h = character.FetchHost(); if (h != null) buffer.Add(h); } }
    [Rva(0xa2de10)] public bool _CheckInHostOrTokenRange(Torappu.Battle.ILocatable target) { throw new NoImpl(0xa2de10); }
    [Rva(0xa2e680)] public bool _ValidateWithTargetFree(Torappu.Battle.Entity target) { { bool ignore = m_targetOptions.ignoreTargetFree; bool some = onlyIgnoreSomeOfTargetFreeCase; var flag = abnormalFlag; var combo = abnormalCombo; if (!ignore && target.isInvincible) return false; if (ignore && some && target.IsStillTargetFreeWithImmuneFlag(flag, combo)) return false; return true; } }
    [Rva(0xa2e830)] public AdvancedSelectorWithHostOrTokenRange() { throw new NoImpl(0xa2e830); }
}
