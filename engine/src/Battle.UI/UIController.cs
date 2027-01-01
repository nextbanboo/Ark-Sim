using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UI;

public partial class UIController : SingletonMonoBehaviour<UIController>, IBattleModule, ISingletonNotAutoCreate
{
    public const string COST_PANEL_TUTORIAL_TARGET = "battle_cost_panel";
    public const float ALERT_INFO_POPUP_TIME = 2f;
    public const float ENEMY_INFO_TOAST_TIME = 5f;
    public const float LEGION_BLAST_CARD_TOAST_TIME = 2f;
    public const float LEGION_TRAP_EFFECT_TOAST_TIME = 2f;
    public const string MISS_TEXT = "miss";
    public const string BLOCKED_TEXT = "block";
    public static Vector3 PREDEFINED_LOCATION_COST_OFFSET;
    public static Vector3 PREDEFINED_LOCATION_LEGION_CARD_PENDING_OFFSET;
    public static Vector3 PREDEFINED_LOCATION_FUNLIVE_PHOTO_PENDING_OFFSET;
    public Camera _uiCamera;
    public Canvas _rootCanvas;
    public Canvas _perspectiveCanvas;
    public UITopBar _topBar;
    public UICharacterInfoPanel _characterInfo;
    public UIFakeBlur _fakeBlur;
    public UICardList _cardList;
    public UIToastController _toastController;
    public UIHintController _hintController;
    public UIAutoBattlePanel _autoBattlePanel;
    public UIBattleSystemMenuPanel _systemMenuPanel;
    public UnityEngine.UI.Image _bottomMask;
    public UICostPanel _costPanel;
    public RectTransform _hudPanel;
    public RectTransform _tempPanel;
    public RectTransform _tempPanelPerspective;
    public UIUnitHUD _unitHud;
    public UIUnitHudPluginHolder _hudPluginHolder;
    public UINumericText _damageText;
    public UINumericText _healText;
    public UINumericText _blockText;
    public UIMessageText _messageText;
    public UIMessageText _messageTextSlow;
    public UIAnimationText _retriggerSkillCostText;
    public UIEnemyGiantBossInfoPanel _enemyBossInfo;
    public UIAnimationPerform _battleAccomplishedPerform;
    public UIDirectionSelector _directionSelector;
    public Torappu.ObjectPool.PoolManager.ObjectConfig[] _additionalPreloads;
    public UIStateNode[] _states;
    public UICharacterMenuState _characterMenuState;
    public UIRemainingAvailableCharacter _remainingCharacter;
    public List<RectTransform> _hideWhenDialog;
    public RectTransform _groupRoot;
    public RectTransform _groupStatic;
    public RectTransform _groupTop;
    public RectTransform _groupTopBar;
    public RectTransform _groupDialogue;
    public RectTransform _groupEnemy;
    public UIEnemyGiantBossInfoPanel m_enemyBossInfo;
    public bool m_isPerspectiveCanvasOn;
    public Camera m_uiPerspectiveCamera;
    public UIStateMachine m_stateMachine;
    public ListDict<UIStateEnum, object> m_stateParams;
    public EventPool<Event> m_eventPool;
    public Dictionary<uint, UIUnitHUD> m_hudMap;
    public BattleFunctionDisableMask m_functionDisableMask;
    public Torappu.UI.UICanvasScalerHelper m_canvasScalerHelper;
    public float m_cameraHudScale;
    public TileInfoController _tileInfoController;
    public VoicePlayer m_voicePlayer;
    public ListDict<RectTransform, bool> m_hideCache;
    public Dictionary<string, RectTransform> m_loadedUIPlugins;
    public Dictionary<string, int> m_runTimeUIPluginRefCount;
    public UIAutoBattlePanel m_autoBattlePanel;
    public UIMinCostIndicatorManager m_minCostIndicatorManager;

    public UIRemainingAvailableCharacter remainingCharacter
    {
        [Rva(0x1384db0)] [Visual] get { return default; }
    }
    public UIStateMachine stateMachine
    {
        [Rva(0x1385000)] [Visual] get { return default; }
    }
    public UIStateEnum currentState
    {
        [Rva(0x1383f50)] [Visual] get { return default; }
    }
    public EventPool<Event> eventPool
    {
        [Rva(0x13842c0)] [Visual] get { return default; }
    }
    public UITopBar topbar
    {
        [Rva(0x1385280)] [Visual] get { return default; }
    }
    public UnityEngine.UI.Image bottomMask
    {
        [Rva(0x1383be0)] [Visual] get { return default; }
    }
    public UICharacterMenuState characterMenuState
    {
        [Rva(0x1383dd0)] [Visual] get { return default; }
    }
    public UIFakeBlur fakeBlur
    {
        [Rva(0x1384340)] [Visual] get { return default; }
    }
    public UIDirectionSelector directionSelector
    {
        [Rva(0x1383fe0)] [Visual] get { return default; }
    }
    public UIAnimationPerform battleAccomplishedPerform
    {
        [Rva(0x1383b60)] [Visual] get { return default; }
    }
    public Transform hudPanel
    {
        [Rva(0x13846b0)] [Visual] get { return default; }
    }
    public UIToastController toastController
    {
        [Rva(0x1385200)] [Visual] get { return default; }
    }
    public UICharacterInfoPanel characterInfo
    {
        [Rva(0x1383d50)] [Visual] get { return default; }
    }
    public UIBattleSystemMenuPanel systemMenuPanel
    {
        [Rva(0x1385080)] [Visual] get { return default; }
    }
    public Canvas perspectiveCanvas
    {
        [Rva(0x1384cb0)] [Visual] get { return default; }
    }
    public UICardList cardList
    {
        [Rva(0x1383cd0)] [Visual] get { return default; }
    }
    public Torappu.UI.UICanvasScalerHelper scalerHelper
    {
        [Rva(0x1384e30)] [Visual] get { return default; }
    }
    public UIAutoBattlePanel autoBattlePanel
    {
        [Rva(0x1383770)] [Visual] get { return default; }
    }
    public RectTransform groupRoot
    {
        [Rva(0x1384430)] [Visual] get { return default; }
    }
    public RectTransform groupStatic
    {
        [Rva(0x13844b0)] [Visual] get { return default; }
    }
    public RectTransform groupTop
    {
        [Rva(0x13845b0)] [Visual] get { return default; }
    }
    public RectTransform groupTopBar
    {
        [Rva(0x1384530)] [Visual] get { return default; }
    }
    public List<RectTransform> hideWhenDialog
    {
        [Rva(0x1384630)] [Visual] get { return default; }
    }
    public RectTransform groupDialogue
    {
        [Rva(0x13843b0)] [Visual] get { return default; }
    }
    public RectTransform tempPanel
    {
        [Rva(0x1385180)] [Visual] get { return default; }
    }
    public RectTransform tempPanelPerspective
    {
        [Rva(0x1385100)] [Visual] get { return default; }
    }
    public Camera camera
    {
        [Rva(0x1383c50)] [Visual] get { return default; }
    }
    public bool isPaused
    {
        [Rva(0x1384a00)] [Visual] get { return default; }
    }
    public bool isPausedButNotInGuideMode
    {
        [Rva(0x1384970)] [Visual] get { return default; }
    }
    public bool isCameraDragValidState
    {
        [Rva(0x1384730)] [Visual] get { return default; }
    }
    public bool enableUIShowCardState
    {
        [Rva(0x1384060)] [Visual] get { return default; }
    }
    public bool isGuideMode { get; set; }
    public bool isPerspectiveCanvasOn
    {
        [Rva(0x1384b30)] [Visual] get { return default; }
        [Rva(0x13854c0)] [Visual] set { }
    }
    public BattleController controller { get; set; }
    public Torappu.AVG.AVGTutorialPanel.IAVGTutorialPanelPlugin avgTutorialPlugin { get; set; }
    public Plugin plugin { get; set; }
    public UIEnemyGiantBossInfoPanel enemyBossInfo
    {
        [Rva(0x1384190)] [Visual] get { return default; }
    }
    public bool showCharacterStatusInDummy
    {
        [Rva(0x1384f00)] [Visual] get { return default; }
    }
    public bool needReleaseIllust
    {
        [Rva(0x1384bb0)] [Visual] get { return default; }
    }
    public UICostPanel costPanel
    {
        [Rva(0x1383ed0)] [Visual] get { return default; }
    }
    [Rva(0x137ad90)] [Visual] public bool HideEnemyBossInfo(bool hide, IUseGiantBossInfoPanel owner) { return default; }
    [Rva(0x137b960)] [Visual] public void OnCardMenuShow(Deck.Card card) { }
    [Rva(0x137a190)] [Visual] public bool CanPluginPressBackButton() { return default; }
    [Rva(0x137bdd0)] [Visual] public void OnCharacterMenuShow(Character character) { }
    [Rva(0x137bcd0)] [Visual] public void OnCharacterMenuHide() { }
    [Rva(0x137c0c0)] [Visual] public void OnFixedUpdate(FP deltaTime) { }
    [Rva(0x137e5d0)] [Visual] public bool SetPaused(bool value, bool quiet, bool force) { return default; }
    [Rva(0x137a2a0)] [Visual] public bool CheckPauseBtnInteractable() { return default; }
    [Rva(0x1380240)] [Visual] public bool TrySetPausedIfPauseBtnInteractable(bool value, bool quiet, bool ignoreGuideMode) { return default; }
    [Rva(0x137dec0)] [Visual] public void RaiseTutorialSignal(string signal) { }
    [Rva(0x137ddd0)] [Visual] public void RaiseTutorialSignalIfRuning(string signal) { }
    [Rva(0x137dfa0)] [Visual] public void RegisterTutorialExtraBattleTarget(string signal, GameObject target) { }
    [Rva(0x1382480)] [Visual] public void _RegisterTutorialTargets() { }
    [Rva(0x1380150)] [Visual] public bool TryMatchingTutorialWaitSignalStringParam(string waitSignal, string paramKey, string targetValue) { return default; }
    [Rva(0x137b7e0)] [Visual] public void OnCardBeginDrag(UICard card) { }
    [Rva(0x137b8a0)] [Visual] public void OnCardEndDrag(UICard card) { }
    [Rva(0x137ba80)] [Visual] public void OnCardToggled(UICard card, bool isOn) { }
    [Rva(0x137ac80)] [Visual] public void HideCharacterInfo(bool unselectActiveCard) { }
    [Rva(0x13806e0)] [Visual] public void UpdateCardListToggleGroup(bool isEnabled) { }
    [Rva(0x137b160)] [Visual] public void OnBottomMaskClicked(object arg) { }
    [Rva(0x137b560)] [Visual] public void OnBottomMaskDrag(object arg) { }
    [Rva(0x137b090)] [Visual] public void OnBottomMaskBeginDrag(object arg) { }
    [Rva(0x137b630)] [Visual] public void OnBottomMaskEndDrag(object arg) { }
    [Rva(0x137b380)] [Visual] public void OnBottomMaskDown(object arg) { }
    [Rva(0x137b700)] [Visual] public void OnBottomMaskUp(object arg) { }
    [Rva(0x137dc30)] [Visual] public void PrepareThenRestartGame() { }
    [Rva(0x137e2f0)] [Visual] public void RestartGame() { }
    [Rva(0x137a730)] [Visual] public Vector2 GameToUIWorldPos(Vector3 position) { return default; }
    [Rva(0x137a5e0)] [Visual] public Vector2 GameToUIPixel(Vector3 position) { return default; }
    [Rva(0x137a540)] [Visual] public void EnableFunction(BattleFunctionDisableMask mask) { }
    [Rva(0x137a4a0)] [Visual] public void DisableFunction(BattleFunctionDisableMask mask) { }
    [Rva(0x137abf0)] [Visual] public bool HasFunction(BattleFunctionDisableMask mask) { return default; }
    [Rva(0x137aec0)] [Visual] public void OnApplicationPause(bool paused) { }
    [Rva(0x1382720)] [Visual] public void _TriggerPauseWhenApplicationPaused() { }
    [Rva(0x1382cd0)] [Visual] public void _UpdateDisableMask(BattleFunctionDisableMask mask) { }
    [Rva(0x1382eb0)] [Visual] public void _UpdateGameInfo() { }
    [Rva(0x1383190)] [Visual] public void _UpdateHudScaleIfNot() { }
    [Rva(0x1381100)] [Visual] public RectTransform _LoadRuntimeUIPluginIfNot(string name) { return default; }
    [Rva(0x1379ce0)] [Visual] public RectTransform AddRuntimeUIPlugin(RtUIPluginPosition position, string name) { return default; }
    [Rva(0x137e130)] [Visual] public void RemoveRuntimeUIPlugin(string name) { }
    [Rva(0x137e6e0)] [Visual] public void SetPlayerSide(PlayerSide side) { }
    [Rva(0x1380d10)] [Visual] public void _InitStateMachine() { }
    [Rva(0x1382820)] [Visual] public void _TryCreatePlugin() { }
    [Rva(0x13809a0)] [Visual] public GameObject _CreatePluginByLevelData(LevelData levelData) { return default; }
    [Rva(0x137e780)] [Visual] public void SetUIStateParam(UIStateEnum targetState, object param) { }
    [Visual] public T GetUIStateParam<T>(UIStateEnum targetState) { return default; }
    [Rva(0x13805f0)] [Visual] public Vector2 UIPixelToWorldVector(Vector2 vector) { return default; }
    [Rva(0x137eff0)] [Visual] public void ShowModifierText(ref Modifier modifier, Transform spawnPoint) { }
    [Rva(0x137f590)] [Visual] public void ShowNumericText(ref Modifier modifier, Transform spawnPoint, UINumericText _text, bool useFixedValue, int value) { }
    [Rva(0x137ec80)] [Visual] public void ShowMessageText(string message, Transform spawnPoint) { }
    [Rva(0x137ee20)] [Visual] public void ShowMessageText(string message, Transform spawnPoint, Color color) { }
    [Rva(0x137f900)] [Visual] public void ShowSlowMessageText(string message, Transform spawnPoint, Color color) { }
    [Rva(0x137f760)] [Visual] public void ShowRetriggerSkillCost(string message, Transform spawnPoint) { }
    [Rva(0x137ea60)] [Visual] public bool ShowGameModeNumericPopup(int value, Transform spawnPoint, Color color) { return default; }
    [Rva(0x137fd90)] [Visual] public void SwitchToBattleFinishService(BattleFinishServiceStateParam param) { }
    [Rva(0x137fc00)] [Visual] public void SwitchToBattleFailedState(BattleFailedStateParam param) { }
    [Rva(0x137fad0)] [Visual] public void SwitchToBattleAccomplishedState() { }
    [Rva(0x137fe80)] [Visual] public void SwitchToDialogState(Torappu.Battle.Dialog.BattleDialogParam param) { }
    [Rva(0x137d730)] [Visual] public void OnSystemMenuCancel() { }
    [Rva(0x137e850)] [Visual] public void ShowDynamicHUDGroup(bool isActive) { }
    [Rva(0x137ebc0)] [Visual] public void ShowHint(string text, UIHintController.BannerStyle style) { }
    [Rva(0x1379f00)] [Visual] public bool AttachHudPlugin(Unit unit, Transform plugin) { return default; }
    [Rva(0x137d980)] [Visual] public void PrepareHideForDialog() { }
    [Rva(0x137e400)] [Visual] public void RestoreHideForDialog() { }
    [Rva(0x137cdc0)] [Visual] public void OnGameReset(BattleController controller) { }
    [Rva(0x137c390)] [Visual] public void OnGameInit(LevelData.Options levelOptions) { }
    [Rva(0x137cb70)] [Visual] public void OnGameReady() { }
    [Rva(0x137d4e0)] [Visual] public void OnGameStart() { }
    [Rva(0x137c730)] [Visual] public void OnGameOver(BattleController.GameResult result) { }
    [Rva(0x137d690)] [Visual] public void OnSwitchToBattleFinish() { }
    [Rva(0x137d830)] [Visual] public void OnUIStateChanged(IUIStateNode stateNode) { }
    [Rva(0x137a870)] [Visual] public Vector3 GetPredefinedLocationByUI(PredefinedLocation location) { return default; }
    [Rva(0x137ff70)] [Visual] public bool TryGetCardPositionByUI(uint cardUniqueId, out Vector3 worldPos) { worldPos = default; return default; }
    [Rva(0x1381d80)] [Visual] public void _OnUnitBorn(Unit unit) { }
    [Rva(0x1380c40)] [Visual] public UIUnitHUD _GetDefaultHud(Unit unit) { return default; }
    [Rva(0x1381b20)] [Visual] public void _OnGiantBossHudUsed(IUseGiantBossInfoPanel target) { }
    [Rva(0x1382190)] [Visual] public void _OnUnitFinish(Unit unit) { }
    [Rva(0x1381c80)] [Visual] public void _OnStateChanged(int newState, int oldState) { }
    [Rva(0x13817c0)] [Visual] public void _OnDisplayEnemyInfo(object arg) { }
    [Rva(0x13814c0)] [Visual] public void _OnBlockAnyRoutes(object arg) { }
    [Rva(0x13819a0)] [Visual] public void _OnDisplayLegionBlastCard(object arg) { }
    [Rva(0x1381620)] [Visual] public void _OnDisplayDeckBuffEffect(object arg) { }
    [Rva(0x13813b0)] [Visual] public void _OnAutoReplayModeChanged(object arg) { }
    [Rva(0x13812a0)] [Visual] public void _OnAutoReplayFinished(object arg) { }
    [Rva(0x137a010)] [Visual] public override void Awake() { }
    [Rva(0x137bef0)] [Visual] public override void OnDestroy() { }
    [Rva(0x1380780)] [Visual] public void Update() { }
    [Rva(0x13833a0)] [Visual] public UIController() { }
    static UIController() { } // .cctor 0x13832f0: static data is imported from original memory
    [Rva(0x1380320)] [Visual] public void _OnGameReset_b__221_0(object arg) { }
    [Rva(0x13804b0)] [Visual] public void _OnGameReset_b__221_1(object arg) { }
    [Rva(0x1380550)] [Visual] public void _OnGameReset_b__221_2(object arg) { }

    public partial class Plugin {
    } // Empty shell: not translated

    public enum Event {
    } // Empty shell: not translated

    public enum RtUIPluginPosition {
    } // Empty shell: not translated
}
