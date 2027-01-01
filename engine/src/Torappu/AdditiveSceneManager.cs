using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AdditiveSceneManager
{
    public Dictionary<string, ManagedSceneEntry> m_scenes;
    public Queue<SceneOperation> m_opQueue;
    public Func<IEnumerator, Coroutine> m_coroutineRunner;
    public Coroutine m_processCoroutine;
    public bool m_isProcessing;
    public Action<string, AdditiveSceneState> onSceneStateChanged;
    public Action<string, string> onBeforeSceneSwitch;
    public Action<string, string> onAfterSceneSwitch;

    public bool isProcessing
    {
        [Rva(0x1ac85f0)] get { throw new NoImpl(0x1ac85f0); }
    }
    public int sceneCount
    {
        [Rva(0x1ac87f0)] get { throw new NoImpl(0x1ac87f0); }
    }
    public bool isUnloading
    {
        [Rva(0x1ac8670)] get { throw new NoImpl(0x1ac8670); }
    }
    [Rva(0x1ac73d0)] public void Init(Func<IEnumerator, Coroutine> coroutineRunner) { throw new NoImpl(0x1ac73d0); }
    [Rva(0x1ac6fc0)] public void Dispose() { throw new NoImpl(0x1ac6fc0); }
    [Rva(0x1ac6f10)] public bool AddScene(IManagedAdditiveScene scene) { throw new NoImpl(0x1ac6f10); }
    [Rva(0x1ac6c90)] public bool AddScene(IManagedAdditiveScene scene, AdditiveSceneOptions options) { throw new NoImpl(0x1ac6c90); }
    [Rva(0x1ac7700)] public bool SwitchScene(string oldSceneAssetPath, IManagedAdditiveScene newScene, AdditiveSceneOptions options, Action onComplete, Action onFailed) { throw new NoImpl(0x1ac7700); }
    [Rva(0x1ac7510)] public bool RemoveScene(string sceneAssetPath, Action onComplete) { throw new NoImpl(0x1ac7510); }
    [Rva(0x1ac7450)] public IEnumerator RemoveAllScenes(bool bySceneTrans) { throw new NoImpl(0x1ac7450); }
    [Rva(0x1ac7100)] public AdditiveSceneState GetSceneState(string sceneAssetPath) { throw new NoImpl(0x1ac7100); }
    [Rva(0x1ac7320)] public bool HasScene(string sceneAssetPath) { throw new NoImpl(0x1ac7320); }
    [Rva(0x1ac72a0)] public bool HasSceneAvailable() { throw new NoImpl(0x1ac72a0); }
    [Rva(0x1ac71d0)] public IManagedAdditiveScene GetScene(string sceneAssetPath) { throw new NoImpl(0x1ac71d0); }
    [Rva(0x1ac7080)] public IEnumerable<string> GetAllScenePaths() { throw new NoImpl(0x1ac7080); }
    [Rva(0x1ac7fb0)] public void _StartProcessQueue() { throw new NoImpl(0x1ac7fb0); }
    [Rva(0x1ac7bd0)] public IEnumerator _ProcessQueue() { throw new NoImpl(0x1ac7bd0); }
    [Rva(0x1ac7ae0)] public IEnumerator _ProcessLoad(string sceneAssetPath, AdditiveSceneOptions options) { throw new NoImpl(0x1ac7ae0); }
    [Rva(0x1ac7eb0)] public IEnumerator _ProcessUnload(string sceneAssetPath, bool bySceneTrans, AdditiveSceneOptions options) { throw new NoImpl(0x1ac7eb0); }
    [Rva(0x1ac7df0)] public IEnumerator _ProcessUnloadAll(bool bySceneTrans) { throw new NoImpl(0x1ac7df0); }
    [Rva(0x1ac7c80)] public IEnumerator _ProcessSwitchScene(string oldSceneAssetPath, IManagedAdditiveScene newScene, bool bySceneTrans, AdditiveSceneOptions options, Action onComplete, Action onFailed) { throw new NoImpl(0x1ac7c80); }
    [Rva(0x1ac8130)] public IEnumerator _WaitForMinLoadingTime(float minLoadingTime) { throw new NoImpl(0x1ac8130); }
    [Rva(0x1ac7a30)] public void _NotifyStateChanged(string sceneAssetPath, AdditiveSceneState state) { throw new NoImpl(0x1ac7a30); }
    [Rva(0x1ac81e0)] public AdditiveSceneManager() { throw new NoImpl(0x1ac81e0); }
    [Rva(0x1ac79d0)] public bool _RemoveAllScenes_b__29_0() { throw new NoImpl(0x1ac79d0); }

    public partial class ManagedSceneEntry
    {
        public IManagedAdditiveScene scene;
        public AdditiveSceneState state;
        public AdditiveSceneOptions options;

        [Rva(0x52acc0)] public ManagedSceneEntry() { }
    }

    public enum SceneOperationType
    {
        Load = 0,
        Unload = 1,
        UnloadAll = 2,
        SwitchScene = 3,
    }

    public partial struct SceneOperation
    {
        public SceneOperationType type;
        public string sceneAssetPath;
        public bool bySceneTrans;
        public IManagedAdditiveScene newScene;
        public AdditiveSceneOptions options;
        public Action onComplete;
        public Action onFailed;

    }
}
