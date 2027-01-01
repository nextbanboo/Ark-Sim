using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class LevelScriptManager
{
    public const int INITIAL_PRELOAD_CNT = 16;
    public Torappu.ObjectPool.ObjectPool<ActionContext> m_actionContextPool;
    public Torappu.ObjectPool.ObjectPool<ActionExecutor> m_actionExecutorPool;
    public Torappu.ObjectPool.ObjectPool<EventActionTrigger> m_eventActionTriggerPool;
    public Torappu.ObjectPool.ObjectPool<LevelScriptRuntime> m_levelScriptRuntimePool;
    public Torappu.ObjectPool.ObjectPool<EventParams> m_eventParamsPool;
    public Torappu.ObjectPool.ObjectPool<ActionExecutor.LevelActionExecutorTracer> m_actionExecutorTracerPool;
    public Dictionary<string, LevelScriptRuntime> levelScriptRuntimeMap;
    public List<string> gatheredLevelScriptKeys;
    public Dictionary<string, LevelScriptData> levelScriptDataMap;

    public Torappu.ObjectPool.ObjectPool<ActionContext> actionContextPool
    {
        [Rva(0x52e660)] get { return m_actionContextPool; }
    }
    public Torappu.ObjectPool.ObjectPool<ActionExecutor> actionExecutorPool
    {
        [Rva(0x523c50)] get { return m_actionExecutorPool; }
    }
    public Torappu.ObjectPool.ObjectPool<EventActionTrigger> eventActionTriggerPool
    {
        [Rva(0x523c40)] get { return m_eventActionTriggerPool; }
    }
    public Torappu.ObjectPool.ObjectPool<LevelScriptRuntime> levelScriptRuntimePool
    {
        [Rva(0x5222c0)] get { return m_levelScriptRuntimePool; }
    }
    public Torappu.ObjectPool.ObjectPool<EventParams> eventParamsPool
    {
        [Rva(0x522390)] get { return m_eventParamsPool; }
    }
    public Torappu.ObjectPool.ObjectPool<ActionExecutor.LevelActionExecutorTracer> actionExecutorTracerPool
    {
        [Rva(0x52cd20)] get { return m_actionExecutorTracerPool; }
    }
    [Rva(0xd74830)] public void OnInit() { throw new NoImpl(0xd74830); }
    [Rva(0xd74ec0)] public void OnRelease() { throw new NoImpl(0xd74ec0); }
    [Rva(0xd74460)] public void LoadAndInitLevelScript(List<BattlePlayerData> playerDataList, LevelData levelData, Torappu.Battle.GameMode.IGameMode gameMode, Torappu.Battle.Runes.Rune.RuneLevelExtraOutput runeExtraData) { throw new NoImpl(0xd74460); }
    [Rva(0xd75090)] public void Setup(LevelScriptData data) { throw new NoImpl(0xd75090); }
    [Rva(0xd75240)] public bool TryGetLevelScript(string levelScriptKey, out LevelScriptRuntime result, bool showWarning) { throw new NoImpl(0xd75240); }
    [Rva(0xd75310)] public LevelScriptManager() { throw new NoImpl(0xd75310); }
}
