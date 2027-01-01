using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SchedulerDriver : IBattleModule
{
    public const int MAIN_SCHEDULER_IDX = -1;
    public BattleController m_controller;
    public SchedulerWrapper m_mainScheduler;
    public ListDict<int, SchedulerWrapper> m_subSchedulers;
    public Action<SchedulerWrapper> m_onSchedulerFinish;

    public SchedulerWrapper mainSchedulerWrapper
    {
        [Rva(0x523c50)] get { return m_mainScheduler; }
    }
    public Scheduler mainScheduler
    {
        [Rva(0x9bbc50)] get { return m_mainScheduler.scheduler; }
    }
    public IEnumerable<KeyValuePair<int, SchedulerWrapper>> subSchedulers
    {
        [Rva(0x9bbc70)] get { throw new NoImpl(0x9bbc70); }
    }
    public Scheduler this[int key]
    {
        [Rva(0x9bbbd0)] get { throw new NoImpl(0x9bbbd0); }
    }
    [Rva(0x9ba110)] public void Init(SchedulerPreInitInfo mainInfo, IEnumerable<SchedulerPreInitInfo> subInfos, Action<SchedulerWrapper> onSchedulerFinish) { throw new NoImpl(0x9ba110); }
    [Rva(0x9bb560)] public void _InitScheduler(in SchedulerPreInitInfo info, Scheduler.SchedulerPreprocessor preprocessor) { throw new NoImpl(0x9bb560); }
    [Rva(0x9bae70)] public void ResetMainScheduler(LevelData levelData, IList<string> enabledHiddenGroups, IList<string> disabledHiddenGroups) { throw new NoImpl(0x9bae70); }
    [Rva(0x9baf70)] public void ResetSubScheduler(int index, LevelData levelData, IList<string> enabledHiddenGroups, IList<string> disabledHiddenGroups) { throw new NoImpl(0x9baf70); }
    [Rva(0x9bb330)] public void StopMainSchedulerCoroutines() { throw new NoImpl(0x9bb330); }
    [Rva(0x9bb3b0)] public void StopSubSchedulerCoroutines(int index) { throw new NoImpl(0x9bb3b0); }
    [Rva(0x9bb180)] public void StopAllSubSchedulerCoroutines() { if (m_subSchedulers != null) foreach (var (_, w) in m_subSchedulers) BattleController.StopAllBattleCoroutines(w.scheduler, false); }
    [Rva(0x9bbaf0)] public void _StopSchedulerCoroutines(Scheduler scheduler) { throw new NoImpl(0x9bbaf0); }
    [Rva(0x9b9f80)] public SchedulerWrapper GetSchedulerWrapper(MapLayer mapLayer) { throw new NoImpl(0x9b9f80); }
    [Rva(0x9b9990)] public void DoScheduleMain() { throw new NoImpl(0x9b9990); }
    [Rva(0x9b9a00)] public void DoScheduleSubAll() { throw new NoImpl(0x9b9a00); }
    [Rva(0x9b9b70)] public void DoScheduleSub(int index) { throw new NoImpl(0x9b9b70); }
    [Rva(0x9bb4f0)] public void _DoScheduler(SchedulerWrapper scheduler) { throw new NoImpl(0x9bb4f0); }
    [Rva(0x9baa90)] public void OnSchedulerFinish(Scheduler scheduler) { SchedulerWrapper wrapped;if(scheduler==m_mainScheduler.scheduler)wrapped=m_mainScheduler;else if(m_subSchedulers==null || !m_subSchedulers.TryGetValue(scheduler.subIndex,out wrapped)){DLog.LogError(LogChannel.BATTLE,string.Format("SchedulerDriver: {0} is not managed.",scheduler.subIndex));return;}wrapped.state=SchedulerState.Finished;if(m_onSchedulerFinish!=null)m_onSchedulerFinish(wrapped);else if(_IsAllFinished())BattleController.instance.FinishGame(BattleController.GameResult.WIN,false,null); }
    [Rva(0x9bb950)] public bool _IsAllFinished() { if (m_mainScheduler.state != SchedulerState.Finished) return false; if (m_subSchedulers != null) foreach (var pair in m_subSchedulers) if (pair.Value.necessary && pair.Value.state != SchedulerState.Finished) return false; return true; }
    [Rva(0x9b9e70)] public bool GetSchedulerStartFrame(int? subSchedulerIdx, out uint startFrameCnt) { throw new NoImpl(0x9b9e70); }
    [Rva(0x9bacc0)] public void RegisterPlugin(Scheduler.IWavePlugin wavePlugin) { throw new NoImpl(0x9bacc0); }
    [Rva(0x5308d0)] public void OnGameReset(BattleController controller) { throw new NoImpl(0x5308d0); }
    [Rva(0x527f60)] public void OnGameInit(LevelData.Options levelOptions) { }
    [Rva(0x527f60)] public void OnGameReady() { }
    [Rva(0x9ba940)] public void OnGameStart() { throw new NoImpl(0x9ba940); }
    [Rva(0x9ba8b0)] public void OnGameOver(BattleController.GameResult result) { BattleController.StopAllBattleCoroutines(m_mainScheduler.scheduler, false); m_mainScheduler.state = 0; if (m_subSchedulers != null) foreach (var (_, w) in m_subSchedulers) BattleController.StopAllBattleCoroutines(w.scheduler, false); }
    [Rva(0x9b9cc0)] public void FinishAllSchedulerCurrentWave(bool alsoFinishFinalEnemies) { throw new NoImpl(0x9b9cc0); }
    [Rva(0x9bbb40)] public SchedulerDriver() { throw new NoImpl(0x9bbb40); }
}
