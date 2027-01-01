using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class GlobalInitializerAndUpdater : SingletonMonoBehaviour<GlobalInitializerAndUpdater>, ISingletonNotAutoCreate
{
    public static string[] ASYNC_LOADING_SCENES;
    public bool m_isInited;
    public List<Action> m_actionsWhenInited;

    [Rva(0x1be6870)] public bool IsInited() { throw new NoImpl(0x1be6870); }
    [Rva(0x1be6aa0)] public static IEnumerator WaitForInitCoroutine(Action nextStep) { throw new NoImpl(0x1be6aa0); }
    [Rva(0x1be6740)] public static void InvokeWhenInitReadyBeforeWaitingCoroutines(Action action) { throw new NoImpl(0x1be6740); }
    [Rva(0x1be6340)] public override void Awake() { throw new NoImpl(0x1be6340); }
    [Rva(0x1be69e0)] public void Update() { throw new NoImpl(0x1be69e0); }
    [Rva(0x1be68e0)] public void OnApplicationQuit() { throw new NoImpl(0x1be68e0); }
    [Rva(0x1be6c30)] public void _DoInitInAwake() { throw new NoImpl(0x1be6c30); }
    [Rva(0x1be7c30)] public static void _SetInstanceToBaseAssemblies(GlobalInitializerAndUpdater inst) { throw new NoImpl(0x1be7c30); }
    [Rva(0x1be7ac0)] public static void _RegisterGlobalListeners() { throw new NoImpl(0x1be7ac0); }
    [Rva(0x1be7bd0)] public static void _SetGraphicTierByPlatform() { throw new NoImpl(0x1be7bd0); }
    [Rva(0x1be7720)] public static void _LoadInitialAssetsImpl(bool isInitLoad) { throw new NoImpl(0x1be7720); }
    [Rva(0x1be6960)] public static void ReloadInitialAssets() { throw new NoImpl(0x1be6960); }
    [Rva(0x1be65a0)] public IEnumerator DoReloadAllMainAssets(GameFlowController.Options options) { throw new NoImpl(0x1be65a0); }
    [Rva(0x1be6b60)] public IEnumerator WaitForSceneResReady(string targetScene) { throw new NoImpl(0x1be6b60); }
    [Rva(0x1be71a0)] public static IEnumerator _ForceUnloadAllAssetsEvenUsed() { throw new NoImpl(0x1be71a0); }
    [Rva(0x1be7b40)] public static void _ReloadRuntimeModulesAfterUnloadAll() { throw new NoImpl(0x1be7b40); }
    [Rva(0x1be6690)] public static IEnumerator ForceUnloadAllEvenUsedAndReloadRuntimeModules() { throw new NoImpl(0x1be6690); }
    [Rva(0x1be7250)] public void _InitAPPDefaultCulture() { throw new NoImpl(0x1be7250); }
    [Rva(0x1be7ff0)] public Coroutine _StartCorotuine(IEnumerator coroutine) { throw new NoImpl(0x1be7ff0); }
    [Rva(0x1be8130)] public GlobalInitializerAndUpdater() { throw new NoImpl(0x1be8130); }
    static GlobalInitializerAndUpdater() { } // .cctor 0x1be8080: static data is imported from original memory
}
