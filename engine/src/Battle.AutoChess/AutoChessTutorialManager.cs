using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.AutoChess;

public partial class AutoChessTutorialManager
{
    public const string TUTORIAL_DRAG_START_TARGET = "key_auto_chess_tutorial_drag_start";
    public const string TUTORIAL_DRAG_END_TARGET = "key_auto_chess_tutorial_drag_end";
    public const int CHAR_ROW = 0;
    public const int EQUIP_ROW = 1;
    public const int DEFAULT_COL_MIN = 100000;
    public const int DEFAULT_COL_MAX = -1;
    public bool m_isStarted;
    public HashSet<string> m_tutorialPlayed;
    public Dictionary<string, TutorialInstBinding> m_instBindings;
    public TutorialOperationConstraint m_operationConstraint;
    public string m_operationConstraintStoryId;
    public bool m_isGamePausedByTutorial;
    public string m_gamePauseStoryId;
    public AutoChessGameStatus.GameStateChecker m_stateChecker;
    public List<Func<Torappu.Battle.DataCenter.AutoChessDataCenter, bool>> m_stateRelatedTutorialSignalList;
    public BlockSubStateTask m_blockBattleEndStateTask;
    public Torappu.AVG.AVGController m_avgController;
    public AutoChessTutorialManagerConfig m_cfg;
    public bool m_borderInited;
    public GridPosition m_validHandCharTileCenter;
    public GridPosition m_validHandEquipTileCenter;
    public GridPosition m_validHandTileRightBorder;
    public GridPosition m_validHandEquipTileRightBorder;

    [Rva(0xc3e200)] public void Start(AutoChessTutorialManagerConfig cfg) { throw new NoImpl(0xc3e200); }
    [Rva(0xc3e830)] public void Stop() { throw new NoImpl(0xc3e830); }
    [Rva(0xc3ccb0)] public bool RegisterHandInst(string key, AutoChessItemType itemType, TutorialInstSelectMode selectMode, string targetId) { throw new NoImpl(0xc3ccb0); }
    [Rva(0xc3c680)] public bool RegisterBattleChar(string key, TutorialInstSelectMode selectMode, string targetId, GridPosition targetPosition) { throw new NoImpl(0xc3c680); }
    [Rva(0xc3ebb0)] public void UnregisterInst(string key) { throw new NoImpl(0xc3ebb0); }
    [Rva(0xc3c3d0)] public void ClearInstRegistry() { throw new NoImpl(0xc3c3d0); }
    [Rva(0xc3e000)] public bool SetGamePaused(bool paused) { throw new NoImpl(0xc3e000); }
    [Rva(0xc3f3c0)] public void _ClearTutorialGamePause() { throw new NoImpl(0xc3f3c0); }
    [Rva(0xc43c40)] public void _UnbindTutorialGamePauseStoryEnd() { throw new NoImpl(0xc43c40); }
    [Rva(0xc40300)] public void _HandleTutorialGamePauseStoryPreEnd(object arg) { throw new NoImpl(0xc40300); }
    [Rva(0xc3f4a0)] public void _ClearTutorialOperationConstraint() { throw new NoImpl(0xc3f4a0); }
    [Rva(0xc3da00)] public bool SetEquipTutorial(string equipKey, string charKey) { throw new NoImpl(0xc3da00); }
    [Rva(0xc3d3d0)] public bool SetDeployTutorial(string charKey, GridPosition targetPosition) { throw new NoImpl(0xc3d3d0); }
    [Rva(0xc3c450)] public bool IsTutorialDragStartValid(int instId) { throw new NoImpl(0xc3c450); }
    [Rva(0xc3c4d0)] public bool IsTutorialDragUIFunctionAllowed() { throw new NoImpl(0xc3c4d0); }
    [Rva(0xc3c530)] public bool IsTutorialOperationValid(AutoChessOperationType operationType, int startInstId, int endInstId, GridPosition startPosition, GridPosition endPosition) { throw new NoImpl(0xc3c530); }
    [Rva(0xc410e0)] public void _RegisterTutorial(string tutorialName) { throw new NoImpl(0xc410e0); }
    [Rva(0xc3f320)] public bool _CheckTutorialPlayed(string tutorialName) { throw new NoImpl(0xc3f320); }
    [Rva(0xc401a0)] public void _HandleStateUpdate() { throw new NoImpl(0xc401a0); }
    [Rva(0xc43040)] public bool _TryTriggerTutorialClip_R1_PREPARE_MAIN(Torappu.Battle.DataCenter.AutoChessDataCenter center) { throw new NoImpl(0xc43040); }
    [Rva(0xc435f0)] public bool _TryTriggerTutorialClip_R2_PREPARE_MAIN(Torappu.Battle.DataCenter.AutoChessDataCenter center) { throw new NoImpl(0xc435f0); }
    [Rva(0xc434a0)] public bool _TryTriggerTutorialClip_R2_BATTLE_START(Torappu.Battle.DataCenter.AutoChessDataCenter center) { throw new NoImpl(0xc434a0); }
    [Rva(0xc432f0)] public bool _TryTriggerTutorialClip_R2_BATTLE_END(Torappu.Battle.DataCenter.AutoChessDataCenter center) { throw new NoImpl(0xc432f0); }
    [Rva(0xc437d0)] public bool _TryTriggerTutorialClip_R3_SP_PREPARE_MAIN(Torappu.Battle.DataCenter.AutoChessDataCenter center) { throw new NoImpl(0xc437d0); }
    [Rva(0xc439a0)] public bool _TryTriggerTutorialClip_R4_PREPARE_MAIN(Torappu.Battle.DataCenter.AutoChessDataCenter center) { throw new NoImpl(0xc439a0); }
    [Rva(0xc43ac0)] public bool _TryTriggerTutorial(Torappu.Battle.DataCenter.AutoChessDataCenter center, AVGStateTutorialTriggerParam param, Action<Torappu.AVG.Story> onCompleted) { throw new NoImpl(0xc43ac0); }
    [Rva(0xc42eb0)] public bool _TryStartTutorial(string triggerKey, Action<Torappu.AVG.Story> onCompleted) { throw new NoImpl(0xc42eb0); }
    [Rva(0xc41180)] public void _TriggerTutorialClip_R1_PREPARE_MAIN_ADDON_1(Torappu.AVG.Story story) { throw new NoImpl(0xc41180); }
    [Rva(0xc41330)] public void _TriggerTutorialClip_R1_PREPARE_MAIN_ADDON_2(Torappu.AVG.Story story) { throw new NoImpl(0xc41330); }
    [Rva(0xc415f0)] public void _TriggerTutorialClip_R1_PREPARE_MAIN_ADDON_3(Torappu.AVG.Story story) { throw new NoImpl(0xc415f0); }
    [Rva(0xc41860)] public void _TriggerTutorialClip_R1_PREPARE_MAIN_ADDON_4(Torappu.AVG.Story story) { throw new NoImpl(0xc41860); }
    [Rva(0xc41960)] public void _TriggerTutorialClip_R2_PREPARE_MAIN_ADDON_1(Torappu.AVG.Story story) { throw new NoImpl(0xc41960); }
    [Rva(0xc41b10)] public void _TriggerTutorialClip_R2_PREPARE_MAIN_ADDON_2(Torappu.AVG.Story story) { throw new NoImpl(0xc41b10); }
    [Rva(0xc41c70)] public void _TriggerTutorialClip_R2_PREPARE_MAIN_ADDON_3(Torappu.AVG.Story story) { throw new NoImpl(0xc41c70); }
    [Rva(0xc41e10)] public void _TriggerTutorialClip_R2_PREPARE_MAIN_ADDON_4(Torappu.AVG.Story story) { throw new NoImpl(0xc41e10); }
    [Rva(0xc3ffb0)] public void _HandleBattleFinished(object arg) { throw new NoImpl(0xc3ffb0); }
    [Rva(0xc3f000)] public bool _CheckRegistrationContext(string key, string commandName, string context) { throw new NoImpl(0xc3f000); }
    [Rva(0xc3f520)] public bool _FailRegistration(string key, string reason) { throw new NoImpl(0xc3f520); }
    [Rva(0xc40e60)] public bool _RegisterInst(string key, int instId, AutoChessItemType itemType) { throw new NoImpl(0xc40e60); }
    [Rva(0xc40bc0)] public bool _IsSelfInst(ChessInst inst, AutoChessItemType itemType) { throw new NoImpl(0xc40bc0); }
    [Rva(0xc40b20)] public bool _IsSelfBattleCharacter(ChessInst inst) { throw new NoImpl(0xc40b20); }
    [Rva(0xc40a40)] public bool _IsInstIdMatched(ChessInst inst, AutoChessItemType itemType, string targetId) { throw new NoImpl(0xc40a40); }
    [Rva(0xc422b0)] public bool _TryGetChessInstById(int instId, out ChessInst targetInst) { throw new NoImpl(0xc422b0); }
    [Rva(0xc426c0)] public bool _TryGetRegisteredInst(string key, AutoChessItemType expectedType, out ChessInst targetInst, out string reason) { throw new NoImpl(0xc426c0); }
    [Rva(0xc42c40)] public bool _TryGetTutorialTargetTiles(GridPosition startPosition, GridPosition endPosition, out Tile startTile, out Tile endTile) { throw new NoImpl(0xc42c40); }
    [Rva(0xc3ec50)] public bool _ApplyTutorialOperation(TutorialOperationConstraint constraint, Tile startTile, Tile endTile) { throw new NoImpl(0xc3ec50); }
    [Rva(0xc43d80)] public void _UnbindTutorialOperationStoryEnd() { throw new NoImpl(0xc43d80); }
    [Rva(0xc40400)] public void _HandleTutorialOperationStoryPreEnd(object arg) { throw new NoImpl(0xc40400); }
    [Rva(0xc40c80)] public void _LogSetOperationFailure(string commandName, string reason) { }
    [Rva(0xc3f140)] public void _CheckTutorialOperationCompleted(object arg) { throw new NoImpl(0xc3f140); }
    [Rva(0xc3ef40)] public string _BuildAVGTriggerKey(string triggerKeyFormat) { throw new NoImpl(0xc3ef40); }
    [Rva(0xc408a0)] public bool _IsAVGControllerValid() { throw new NoImpl(0xc408a0); }
    [Rva(0xc409c0)] public bool _IsAVGRunning() { throw new NoImpl(0xc409c0); }
    [Rva(0xc40500)] public bool _HasRunningAVGStory() { throw new NoImpl(0xc40500); }
    [Rva(0xc42e00)] public void _TryRaiseAVGSignal(string signal) { throw new NoImpl(0xc42e00); }
    [Rva(0xc40fd0)] public void _RegisterTutorialTarget(string targetKey, GridPosition validChessPos) { throw new NoImpl(0xc40fd0); }
    [Rva(0xc42a40)] public bool _TryGetRightmostCharacterHandTile(out GridPosition targetPos) { throw new NoImpl(0xc42a40); }
    [Rva(0xc3fe60)] public GridPosition _GetValidHandCharTileCenter() { throw new NoImpl(0xc3fe60); }
    [Rva(0xc3fed0)] public GridPosition _GetValidHandEquipTileCenter() { throw new NoImpl(0xc3fed0); }
    [Rva(0xc3ff40)] public GridPosition _GetValidHandEquipTileRightBorder() { throw new NoImpl(0xc3ff40); }
    [Rva(0xc40f30)] public void _RegisterRightmostCharacterHandTarget(string targetKey) { throw new NoImpl(0xc40f30); }
    [Rva(0xc424d0)] public bool _TryGetFirstBattleFieldCharacterPos(out GridPosition targetPos) { throw new NoImpl(0xc424d0); }
    [Rva(0xc40dc0)] public void _RegisterFirstBattleFieldCharacterTarget(string targetKey) { throw new NoImpl(0xc40dc0); }
    [Rva(0xc41f10)] public bool _TryGetAreaCenterTile(List<GridPosition> targetPositions, out GridPosition targetPos) { throw new NoImpl(0xc41f10); }
    [Rva(0xc40590)] public void _InitBorderPositions() { throw new NoImpl(0xc40590); }
    [Rva(0xc40d00)] public void _RegisterAreaCenterTarget(string targetKey, List<GridPosition> targetPositions) { throw new NoImpl(0xc40d00); }
    [Rva(0xc3f950)] public void _FetchTargetAndSignal_R1_PREPARE_MAIN() { throw new NoImpl(0xc3f950); }
    [Rva(0xc3f6b0)] public void _FetchTargetAndSignal_R1_PREPARE_MAIN_ADDON_1() { throw new NoImpl(0xc3f6b0); }
    [Rva(0xc3f720)] public void _FetchTargetAndSignal_R1_PREPARE_MAIN_ADDON_2() { throw new NoImpl(0xc3f720); }
    [Rva(0xc3f880)] public void _FetchTargetAndSignal_R1_PREPARE_MAIN_ADDON_3() { throw new NoImpl(0xc3f880); }
    [Rva(0xc3f5e0)] public void _FetchTargetAndSignal_PLACE_ON_BATTLEFIELD(object arg) { throw new NoImpl(0xc3f5e0); }
    [Rva(0xc40030)] public void _HandleDataChanged(object arg) { throw new NoImpl(0xc40030); }
    [Rva(0xc3fb80)] public void _FetchTargetAndSignal_R2_PREPARE_MAIN() { throw new NoImpl(0xc3fb80); }
    [Rva(0xc3faa0)] public void _FetchTargetAndSignal_R2_PREPARE_MAIN_ADDON_1() { throw new NoImpl(0xc3faa0); }
    [Rva(0xc3fb10)] public void _FetchTargetAndSignal_R2_PREPARE_MAIN_ADDON_2() { throw new NoImpl(0xc3fb10); }
    [Rva(0xc3fbf0)] public void _FetchTargetAndSignal_R3_SP_PREPARE_MAIN(Torappu.Battle.DataCenter.AutoChessDataCenter center) { throw new NoImpl(0xc3fbf0); }
    [Rva(0xc3fcc0)] public void _FetchTargetAndSignal_R4_PREPARE_MAIN() { throw new NoImpl(0xc3fcc0); }
    [Rva(0xc43ec0)] public AutoChessTutorialManager() { throw new NoImpl(0xc43ec0); }
    [Rva(0xc3eb40)] public void __TryTriggerTutorialClip_R2_BATTLE_END_b__53_0(Torappu.AVG.Story _) { throw new NoImpl(0xc3eb40); }

    public enum TutorialInstSelectMode {
    } // Empty shell: not translated

    public partial struct TutorialInstBinding {
    } // Empty shell: not translated

    public partial struct TutorialOperationConstraint {
    } // Empty shell: not translated

    public partial class BlockSubStateTask {
    } // Empty shell: not translated

    public partial class AutoChessTutorialManagerConfig
    {
        public List<int> bossRoundFocusMapBoundPos;
        public List<int> bossRoundFocusBossPos;

        [Rva(0x52acc0)] public AutoChessTutorialManagerConfig() { }
    }

    public partial struct AVGStateTutorialTriggerParam {
    } // Empty shell: not translated
}
