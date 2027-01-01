using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class WangVisualStoneCtrlAbility : CastOnTileAbility
{
    public string _envSystemId;
    public WangVisualStoneMarkAbility _buildStoneAbility;
    public int _extraBuildCnt;
    public AbilityEventCounter m_progressSource;
    public WangStoneTriggerManager m_stoneManager;
    public WangStoneTriggerManager.StoneType m_stoneType;
    public int m_remainingBuildCnt;
    public ObjectPtr<Character> m_charOwner;

    public bool hasRemainingBuildCnt
    {
        [Rva(0x1061420)] get { return m_remainingBuildCnt > 0; }
    }
    [Rva(0x1060ae0)] public override void DoAttach(Entity owner) {
        base.DoAttach(owner);
        var character = owner as Character;
        var env = BattleController.instance.GetEnvSystemByKey(_envSystemId, true, null);
        m_stoneType = (WangStoneTriggerManager.StoneType)character.data.mainSkillIndex;
        m_stoneManager = env.GetManager<WangStoneTriggerManager>();
        _buildStoneAbility.Attach(owner);
        m_progressSource = GetComponentInChildren<AbilityEventCounter>();
        m_charOwner = character;
        m_remainingBuildCnt = 0;
    }
    [Rva(0x1060fa0)] public override void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0x1060fa0); }
    [Rva(0x1060f00)] public override void OnDetached() { base.OnDetached();m_progressSource=null;m_remainingBuildCnt=0;_buildStoneAbility.Detach(); }
    [Rva(0x1060d10)] public override void DoSetData(Entity owner, Options options) {
        base.DoSetData(owner, options);
        options.signalId = string.Format("{0}.{1}", options.signalId, 1);
        _buildStoneAbility.SetData(owner, options);
        m_remainingBuildCnt = 0;
    }
    [Rva(0x1060780)] public override bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { if (base.CastDirectly(finishCb, firstAttack) && blackboard != null && blackboard.Count > 0 && blackboard.TryGetInt("row", out int row) && blackboard.TryGetInt("col", out int col) && Map.instance.TryGetTile(new GridPosition(row, col), out var tile))
        {
            m_remainingBuildCnt += 1 + _extraBuildCnt;
            m_stoneManager.AddBuildStoneSequence(m_stoneType, tile.gridPosition, this, _extraBuildCnt);
            return true;
        }
        _buildStoneAbility.RunFailedActions();
        return false; }
    [Rva(0x10609b0)] public void ClearAllPendingRequests() { if (_buildStoneAbility.isAffecting && m_progressSource != null && !m_progressSource.isNotCountNext) _buildStoneAbility.InterruptIfNot(); m_stoneManager.RemoveBuildStoneSequence(m_stoneType, this); m_remainingBuildCnt = 0; }
    [Rva(0x1061210)] public void RemoveStoneMark(GridPosition pos, bool isOverlapped) { _buildStoneAbility.RemoveStoneMark(pos, isOverlapped); }
    [Rva(0x1060400)] public bool BuildStone(WangStoneTriggerManager.BuildStoneRequest request, out bool extraBuildUsedUp, out bool buildPosUsedUp) { extraBuildUsedUp = false;
        buildPosUsedUp = false;
        if (_buildStoneAbility.isCasting)
            return false;
        var pos = request.centerPos;
        bool free = request.isFreeBuild;
        if (m_progressSource != null && !free && (m_progressSource.remainingCount < 1 || m_charOwner.isValid && !m_charOwner.Lock().skill.isAffecting))
        {
            extraBuildUsedUp = true;
            m_remainingBuildCnt = MathUtil.Max(0, m_remainingBuildCnt - request.extraBuildCnt - 1);
            return false;
        }
        _buildStoneAbility.blackboard.Assign("row", (float)pos.row);
        _buildStoneAbility.blackboard.Assign("col", (float)pos.col);
        buildPosUsedUp = !_buildStoneAbility.CastDirectly(_OnSubAbilityFinished, true);
        if (free && m_progressSource != null)
        {
            m_progressSource.NotCountTimes(true);
            m_progressSource.NotEmitSpareShotAudioNext(true);
        }
        return !buildPosUsedUp; }
    [Rva(0x1061140)] public void RemoveBuildRequest(WangStoneTriggerManager.BuildStoneRequest request) { m_remainingBuildCnt = MathUtil.Max(0, m_remainingBuildCnt - (request.isFreeBuild ? 1 : 0) - request.extraBuildCnt); }
    [Rva(0x10612c0)] public void _OnSubAbilityFinished(Ability ability, FinishReason reason, bool resetCd) { m_remainingBuildCnt = MathUtil.Max(0, m_remainingBuildCnt - 1); }
    [Rva(0x1060e90)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0x1061390)] public WangVisualStoneCtrlAbility() { throw new NoImpl(0x1061390); }
}
