using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class GameFlowController : SingletonMonoBehaviour<GameFlowController>, ISingletonNotAutoCreate
{
    public const float ASYNC_SCENE_LOAD_MAX_PROGRESS = 0.800000012f;
    public const float LOADING_MODE_MIN_WAITING_TIME = 0.5f;
    public const string WHITE_LOADING_ILLUST_ID = "loading_white";
    public static object s_transitionLockOwner;
    public static string s_transitionLockReason;
    public ListSet<string> m_addingScenes;
    public bool m_isTransiting;
    public SceneBundle m_sceneBundle;
    public SceneBundle m_addingSceneBundle;
    public IAddtiveBattleScene m_addtiveBattleScene;
    public bool m_isAdditiveUnloading;
    public LoadSceneInfoManager m_loadSceneInfoMgr;
    public AdditiveSceneManager m_additiveSceneMgr;
    public static Action<string, string> beforeSceneLoadingStart;
    public static Action<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.LoadSceneMode> onSceneLoaded;
    public static Action<UnityEngine.SceneManagement.Scene> onSceneUnloaded;
    public bool m_isShowBlackLoading;
    public bool m_isShowSceneLoading;
    public static Action<string, string> beforeSceneTransition;

    public static bool isTransiting
    {
        [Rva(0x1be5680)] get { throw new NoImpl(0x1be5680); }
    }
    public static AdditiveSceneManager additiveSceneManager
    {
        [Rva(0x1be5280)] get { throw new NoImpl(0x1be5280); }
    }
    public static SceneBundle currentSceneBundle
    {
        [Rva(0x1be5440)] get { throw new NoImpl(0x1be5440); }
    }
    public static string currentScene
    {
        [Rva(0x1be54f0)] get { throw new NoImpl(0x1be54f0); }
    }
    public static SceneBundle currentAddingSceneBundle
    {
        [Rva(0x1be5390)] get { throw new NoImpl(0x1be5390); }
    }
    public static IAddtiveBattleScene currAddtiveBattleScene
    {
        [Rva(0x1be52f0)] get { throw new NoImpl(0x1be52f0); }
    }
    public static bool isUnloadingAdditiveScene
    {
        [Rva(0x1be57b0)] get { throw new NoImpl(0x1be57b0); }
    }
    public static bool hasAdditiveScene
    {
        [Rva(0x1be5570)] get { throw new NoImpl(0x1be5570); }
    }
    public static bool isTransitionLocked
    {
        [Rva(0x1be5750)] get { throw new NoImpl(0x1be5750); }
    }
    [Rva(0x1be1f60)] public override void OnInit() { throw new NoImpl(0x1be1f60); }
    [Rva(0x1be1e00)] public override void OnDestroy() { throw new NoImpl(0x1be1e00); }
    [Rva(0x1be1ae0)] public static RecentLoadSceneMode GetRecentLoadSceneMode(UnityEngine.SceneManagement.Scene scene) { throw new NoImpl(0x1be1ae0); }
    [Rva(0x1be1cf0)] public static bool IsMainScene(UnityEngine.SceneManagement.Scene scene) { throw new NoImpl(0x1be1cf0); }
    [Rva(0x1be2490)] public static bool StartScene(string sceneName, Options options) { throw new NoImpl(0x1be2490); }
    [Rva(0x1be2570)] public static bool StartScene(string sceneName) { throw new NoImpl(0x1be2570); }
    [Rva(0x1be1700)] public static bool AddScene(string sceneName) { throw new NoImpl(0x1be1700); }
    [Rva(0x1be1670)] public static bool AddAdditiveBattleScene(IAddtiveBattleScene battleScene) { throw new NoImpl(0x1be1670); }
    [Rva(0x1be21f0)] public static bool RemoveAdditiveBattleScene() { throw new NoImpl(0x1be21f0); }
    [Rva(0x1be1d60)] public AsyncOperation LoadAdditiveSceneAsync(string sceneName, UnityEngine.SceneManagement.LoadSceneMode mode) { throw new NoImpl(0x1be1d60); }
    [Rva(0x1be22f0)] public static void StartSceneAnyway(string sceneName) { throw new NoImpl(0x1be22f0); }
    [Rva(0x1be23b0)] public static void StartSceneAnyway(string sceneName, Options options) { throw new NoImpl(0x1be23b0); }
    [Rva(0x1be2690)] public static WaitForSceneLoaded StartWaitForSceneLoaded(string sceneName) { throw new NoImpl(0x1be2690); }
    [Rva(0x1be2920)] public static bool TryAcquireTransitionLock(object owner, string reason) { throw new NoImpl(0x1be2920); }
    [Rva(0x1be2140)] public static void ReleaseTransitionLock(object owner) { throw new NoImpl(0x1be2140); }
    [Rva(0x1be19f0)] public static bool CheckTransitionAllowed(string target) { throw new NoImpl(0x1be19f0); }
    [Rva(0x1be4130)] public bool _StartScene(string sceneName, Options options) { throw new NoImpl(0x1be4130); }
    [Rva(0x1be44f0)] public bool _StartScene(string sceneName) { throw new NoImpl(0x1be44f0); }
    [Rva(0x1be3f80)] public void _StartSceneAnyway(string sceneName, Options options) { throw new NoImpl(0x1be3f80); }
    [Rva(0x1be45a0)] public IEnumerator _TransitSceneCoroutine(string sceneName, Options options) { throw new NoImpl(0x1be45a0); }
    [Rva(0x1be3730)] public IEnumerator _LoadEmptySceneToClear(Options options) { throw new NoImpl(0x1be3730); }
    [Rva(0x1be32f0)] public IEnumerator _DoCommonClearLogic(Options options) { throw new NoImpl(0x1be32f0); }
    [Rva(0x1be3b00)] public void _OnSceneLoaded(string sceneName) { throw new NoImpl(0x1be3b00); }
    [Rva(0x1be3de0)] public IEnumerator _ShowBlackLoading() { throw new NoImpl(0x1be3de0); }
    [Rva(0x1be3490)] public IEnumerator _HideBlackLoading() { throw new NoImpl(0x1be3490); }
    [Rva(0x1be3e90)] public IEnumerator _ShowSceneLoading(string illustId, bool useWhiteLoadingMask) { throw new NoImpl(0x1be3e90); }
    [Rva(0x1be3540)] public IEnumerator _HideSceneLoading() { throw new NoImpl(0x1be3540); }
    [Rva(0x1be33e0)] public IEnumerator _HideBlackAndSceneLoading() { throw new NoImpl(0x1be33e0); }
    [Rva(0x1be3be0)] public IEnumerator _PrepareLoadingsBeforeTransition() { throw new NoImpl(0x1be3be0); }
    [Rva(0x1be35f0)] public IEnumerator _LiteLoadBattleFinish(string sceneName, Options options) { throw new NoImpl(0x1be35f0); }
    [Rva(0x1be2d90)] public bool _AddScene(string name) { throw new NoImpl(0x1be2d90); }
    [Rva(0x1be2cc0)] public IEnumerator _AddSceneCoroutine(string name) { throw new NoImpl(0x1be2cc0); }
    [Rva(0x1be2ad0)] public bool _AddAdditiveBattleScene(IAddtiveBattleScene battleScene) { throw new NoImpl(0x1be2ad0); }
    [Rva(0x1be2a20)] public IEnumerator _AddAdditiveBattleSceneCoroutine() { throw new NoImpl(0x1be2a20); }
    [Rva(0x1be3d60)] public bool _RemoveAdditiveBattleScene() { throw new NoImpl(0x1be3d60); }
    [Rva(0x1be3c90)] public IEnumerator _RemoveAdditiveBattleSceneCoroutine(bool bySceneTrans) { throw new NoImpl(0x1be3c90); }
    [Rva(0x1be3290)] public static void _DeletePersistentRes() { throw new NoImpl(0x1be3290); }
    [Rva(0x1be1a50)] public static void DeleteAllPlayerPrefs() { throw new NoImpl(0x1be1a50); }
    [Rva(0x1be3030)] public static void _DeleleAllPlayerPrefs() { throw new NoImpl(0x1be3030); }
    [Rva(0x1be3a30)] public void _MayOverrideNextScene(string fromScene, string toScene, ref Options options) { throw new NoImpl(0x1be3a30); }
    [Rva(0x1be46e0)] public bool _TryHookStoryScene(string fromScene, string toScene, ref Options options) { throw new NoImpl(0x1be46e0); }
    [Rva(0x1be3950)] public static IEnumerator _LoadTargetSceneAsync(string sceneName, Options options) { throw new NoImpl(0x1be3950); }
    [Rva(0x1be3840)] public static IEnumerator _LoadTargetSceneAsyncFastMode(string sceneName, Options options, LatchUtils.InvokeWhenUnlock activeSceneLatch) { throw new NoImpl(0x1be3840); }
    [Rva(0x1be2f30)] public static void _BeforeSceneLoadingStart() { throw new NoImpl(0x1be2f30); }
    [Rva(0x1be1910)] public static bool CheckIsInBattleScene() { throw new NoImpl(0x1be1910); }
    [Rva(0x1be1980)] public static bool CheckIsInStoryScene() { throw new NoImpl(0x1be1980); }
    [Rva(0x1be4cc0)] public GameFlowController() { throw new NoImpl(0x1be4cc0); }
    [Rva(0x1be2a00)] public Coroutine _OnInit_b__18_0(IEnumerator routine) { throw new NoImpl(0x1be2a00); }
    [Rva(0x1be2a10)] public bool __AddAdditiveBattleSceneCoroutine_b__83_0() { throw new NoImpl(0x1be2a10); }
    [Rva(0x1be2a10)] public bool __RemoveAdditiveBattleSceneCoroutine_b__85_0() { throw new NoImpl(0x1be2a10); }

    public partial struct Options
    {
        public static Options DEFAULT;
        public static Options FAST_MODE;
        public static Options LOADING_MODE;
        public static Options FAST_LOADING_MODE;
        public ISceneParam param;
        public bool unloadAllAssets;
        public bool reloadAllAssets;
        public bool stopMusic;
        public bool notUseEmptySceneToClear;
        public bool dontResetTimeScale;
        public string loadingIllust;
        public bool useWhiteLoadingMask;
        public Mode mode;
        public Torappu.UI.UIMaskType maskType;
        public bool deletePersistentRes;
        public bool enableForceUnloading;

        static Options() { } // .cctor 0x1bee220: static data is imported from original memory

        public enum Mode
        {
            DEFAULT = 0,
            FAST_MODE = 1,
            LOADING_MODE = 2,
            LITE_BATTLE_FINISH = 3,
        }
    }

    public enum RecentLoadSceneMode
    {
        NONE = 0,
        SINGLE = 1,
        ADDITIVE = 2,
    }

    public partial struct WaitForSceneLoaded
    {
        public string m_key;
        public uint m_seqnum;
        public Func<string, uint, bool> m_keepWaitingFunc;

        [Rva(0x1bff070)] public WaitForSceneLoaded(string key, uint seqnum, Func<string, uint, bool> keepWaitingFunc) : this() { throw new NoImpl(0x1bff070); }
        [Rva(0x1bff040)] public bool KeepWaiting() { throw new NoImpl(0x1bff040); }
    }

    public partial class LoadSceneMeta
    {
        public UnityEngine.SceneManagement.LoadSceneMode loadMode;
        public uint seqnum;

        [Rva(0x1bea340)] public void Load(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode loadMode, uint seqnum) { throw new NoImpl(0x1bea340); }
        [Rva(0x52acc0)] public LoadSceneMeta() { }
    }

    public partial class LoadSceneInfoManager
    {
        public Dictionary<string, LoadSceneMeta> m_loadSceneInfo;
        public Hypergryph.ToolKits.LocalGenericPool<LoadSceneMeta> m_metaPool;
        public uint m_sceneLoadSeqNum;

        [Rva(0x1be9cb0)] public void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode loadMode) { throw new NoImpl(0x1be9cb0); }
        [Rva(0x1be9e30)] public void OnSceneUnloaded(UnityEngine.SceneManagement.Scene scene) { throw new NoImpl(0x1be9e30); }
        [Rva(0x1be9bb0)] public LoadSceneMeta GetLoadSceneMeta(UnityEngine.SceneManagement.Scene scene) { throw new NoImpl(0x1be9bb0); }
        [Rva(0x1be9ab0)] public LoadSceneMeta GetLoadSceneMeta(string sceneName) { throw new NoImpl(0x1be9ab0); }
        [Rva(0x1be9f70)] public WaitForSceneLoaded WaitForSceneLoaded(string sceneName) { throw new NoImpl(0x1be9f70); }
        [Rva(0x1bea160)] public bool _KeepWaitingForSceneLoaded(string sceneName, uint lastSeqNum) { throw new NoImpl(0x1bea160); }
        [Rva(0x1bea0d0)] public static string _GetSceneKey(UnityEngine.SceneManagement.Scene scene) { throw new NoImpl(0x1bea0d0); }
        [Rva(0x1bea230)] public LoadSceneInfoManager() { throw new NoImpl(0x1bea230); }
    }
}
