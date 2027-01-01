using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Dialog;

public partial class DialogController : Scheduler.IWavePlugin
{
    public Torappu.AVG.AVGParser m_parser;
    public Torappu.Resource.DirectAssetLoader m_assetLoader;
    public PeriodicTimer m_intervalTicker;
    public ListDict<string, ObjectPtr<Torappu.Battle.Effects.Effect>> m_effects;
    public Action<BattleDialogParam> onSignalStart;
    public System.Action onSignalEnd;
    public Dictionary<int, string> m_beforeBattleSignals;
    public Dictionary<int, string> m_afterBattleSignals;
    public bool m_hasPlayedAfterBattleSignal;
    public Coroutine m_delayCoroutine;
    public bool m_gameHasFinished;
    public ListDict<GameModeMeta.GameModeType, DialogControllerGameModePlugin> m_gameModePlugin;
    public BattleStoryTree m_storyTree;
    public bool m_isBlockingContinue;
    public List<string> m_pendingSignal;
    public List<SignalWithSource> m_pendingSourceSignal;
    public ListDict<string, string> m_signalHook;
    public string m_currentSignal;
    public Entity m_currentSource;
    public DialogControllerGameModePlugin m_modePlugin;
    public Dictionary<string, DialogueActionCommand> m_actionCommands;
    public Blackboard m_blackboard;
    public List<Entity> m_dialogTargets;

    public Torappu.Resource.DirectAssetLoader assetLoader
    {
        [Rva(0xd4fcb0)] [Visual] get { return default; }
    }
    public bool isPlaying
    {
        [Rva(0xd4fd70)] [Visual] get { return default; }
    }
    public BattleStoryTree storyTree
    {
        [Rva(0xd4fde0)] [Visual] get { return default; }
    }
    public bool IsBlockingContinue
    {
        [Rva(0xd4fc50)] [Visual] get { return default; }
    }
    public Blackboard blackboard
    {
        [Rva(0xd4fd10)] [Visual] get { return default; }
    }
    [Rva(0xd48570)] [Visual] public bool ExecuteCommandByIndex(ref int commandIndex, int decision, out Torappu.AVG.Command command) { command = default; return default; }
    [Rva(0xd49d10)] [Visual] public void SetBlockingContinue() { }
    [Rva(0xd4a420)] [Visual] public void TriggerContinue() { }
    [Rva(0xd4ed80)] [Visual] public void _InitCommandDicIfNot() { }
    [Rva(0xd4e4b0)] [Visual] public Character _GetCharNpc(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4e920)] [Visual] public Enemy _GetEnemyNpc(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4e600)] [Visual] public Enemy _GetEnemyNpcByAlias(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4ead0)] [Visual] public Unit _GetNpc(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4eb90)] [Visual] public Unit _GetUnit(string id) { return default; }
    [Rva(0xd4afe0)] [Visual] public bool _DoExecuteActionArray(Torappu.AVG.Command command, string actionKey) { return default; }
    [Rva(0xd481f0)] [Visual] public bool DoExecuteActionArrayByBlackboard(Torappu.AVG.Command command, DialogueActionCommand actionCommand) { return default; }
    [Rva(0xd4ef00)] [Visual] public void _MarkAsDialogTarget(Entity entity, bool isDialogTarget) { }
    [Rva(0xd49460)] [Visual] public void Init() { }
    [Rva(0xd4acb0)] [Visual] public Dictionary<int, string> _CollectBeforeBattleSignal() { return default; }
    [Rva(0xd4a980)] [Visual] public Dictionary<int, string> _CollectAfterBattleSignal() { return default; }
    [Rva(0xd47fe0)] [Visual] public void Clear() { }
    [Rva(0xd49d70)] [Visual] public void StartDialogWithDelay(string signal, float delay) { }
    [Rva(0xd4f0f0)] [Visual] public IEnumerator _StartDialogDelayDialog(string signal, float delay) { return default; }
    [Rva(0xd49fa0)] [Visual] public void StartDialog(string signal) { }
    [Rva(0xd4a060)] [Visual] public void StartDialog(string signal, Entity source) { }
    [Rva(0xd4a220)] [Visual] public void StopCurrentDialog() { }
    [Rva(0xd498b0)] [Visual] public void OnTick(FP delatTime) { }
    [Rva(0xd4a5e0)] [Visual] public bool TryStartPendingSourceSignal() { return default; }
    [Rva(0xd47e00)] [Visual] public void AddSignalHook(string originSignal, string targetSignal) { }
    [Rva(0xd4a480)] [Visual] public void TryStartPendingSignal() { }
    [Rva(0xd497b0)] [Visual] public bool IsSignalValid(SignalWithSource signalWithSource) { return default; }
    [Rva(0xd4b130)] [Visual] public bool _DoStartSignal(BattleDialogType type) { return default; }
    [Rva(0xd489c0)] [Visual] public Dictionary<string, BattleStoryTree.Executor> GetExecutors() { return default; }
    [Rva(0xd484c0)] [Visual] public IEnumerator EndDialog() { return default; }
    [Rva(0xd4c3d0)] [Visual] public bool _ExecuteEnd(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4bcd0)] [Visual] public bool _ExecuteCondition(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4d650)] [Visual] public bool _ExecutePredicate(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4e220)] [Visual] public bool _ExecuteTrue(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4c9d0)] [Visual] public bool _ExecuteHeader(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4b500)] [Visual] public bool _ExecuteActionArray(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4bdf0)] [Visual] public bool _ExecuteCreateEffect(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4c730)] [Visual] public bool _ExecuteFinishEffect(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4e290)] [Visual] public bool _ExecuteWithdrawById(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4f1e0)] [Visual] public bool _WithdrawWithId(string id, IEnumerable<Entity> entities, bool withoutAnim) { return default; }
    [Rva(0xd4f660)] [Visual] public bool _WithdrawWithoutPosLimit(bool withoutAnim, string id) { return default; }
    [Rva(0xd4d7b0)] [Visual] public bool _ExecuteSetPosition(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4f4c0)] [Visual] public bool _WithdrawWithPosLimit(bool withoutAnim, string id, int row, int col) { return default; }
    [Rva(0xd4b670)] [Visual] public bool _ExecuteCameraFocusTo(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4b9d0)] [Visual] public bool _ExecuteCameraScale(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4d1e0)] [Visual] public bool _ExecutePlayAnim(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4d6c0)] [Visual] public bool _ExecuteResetCamera(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4de10)] [Visual] public bool _ExecuteSummonTrap(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4db40)] [Visual] public bool _ExecuteSummonEnemy(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4cd80)] [Visual] public bool _ExecuteMoveEnemy(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4c260)] [Visual] public bool _ExecuteEmoji(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4bb60)] [Visual] public bool _ExecuteChangeSignal(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4e100)] [Visual] public bool _ExecuteTimeScale(Torappu.AVG.Command command) { return default; }
    [Rva(0xd4d920)] [Visual] public bool _ExecuteShake(Torappu.AVG.Command command) { return default; }
    [Rva(0xd48640)] [Visual] public bool ExecuteCommand(Torappu.AVG.Command command) { return default; }
    [Rva(0xd48060)] [Visual] public List<BattleDialogOption> ConstructOptionsFromCommand(Torappu.AVG.Command command) { return default; }
    [Rva(0xd48760)] [Visual] public void FinishGame() { }
    [Rva(0xd488e0)] [Visual] public string GetBeforeBattleSignal(int subIndex) { return default; }
    [Rva(0xd48800)] [Visual] public string GetAfterBattleSignal(int subIndex) { return default; }
    [Rva(0xd47ec0)] [Visual] public bool CheckContainsValidAfterBattleSignal(int subIndex) { return default; }
    [Rva(0xd493a0)] [Visual] public bool HasWaveBeforeBattle(int subIndex) { return default; }
    [Rva(0xd492b0)] [Visual] public bool GetHasWaveAfterBattle(int subIndex) { return default; }
    [Rva(0xd4a8c0)] [Visual] public IEnumerator WaveBeforeBattle(int subIndex) { return default; }
    [Rva(0xd4a800)] [Visual] public IEnumerator WaveAfterBattle(int subIndex) { return default; }
    [Rva(0xd4f740)] [Visual] public DialogController() { }
    [Rva(0xd4a790)] [Visual] public bool _WaveBeforeBattle_b__96_0() { return default; }
    [Rva(0xd4a790)] [Visual] public bool _WaveBeforeBattle_b__96_1() { return default; }
    [Rva(0xd4a790)] [Visual] public bool _WaveAfterBattle_b__97_0() { return default; }
    [Rva(0xd4a790)] [Visual] public bool _WaveAfterBattle_b__97_1() { return default; }

    public partial class DialogControllerGameModePlugin {
    } // Empty shell: not translated

    public partial struct SignalWithSource {
    } // Empty shell: not translated
}
