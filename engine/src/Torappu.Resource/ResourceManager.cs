using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Resource;

public static partial class ResourceManager
{
    public static IResourceManager s_instance;

    public static IResourceManager instance
    {
        [Rva(0x6ad4780)] [Visual] get { return default; }
    }
    public static bool inited
    {
        [Rva(0x6ad46f0)] [Visual] get { return default; }
    }
    [Rva(0x6ad3fb0)] [Visual] public static void ResourceManagerEntryOnly_SetImplementation(IResourceManager inst) { }
    [Rva(0x6ad3560)] [Visual] public static void InitIfNot() { }
    [Rva(0x6ad3250)] [Visual] public static void ForceReInit() { }
    [Rva(0x6ad3440)] [Visual] public static string GetDebugStr() { return default; }
    [Visual] public static T Load<T>(string path) where T : UnityEngine.Object { return default; }
    [Rva(0x6ad3c90)] [Visual] public static UnityEngine.Object Load(string path) { return default; }
    [Visual] public static AsyncResource LoadAsync<T>(string path) where T : UnityEngine.Object { return default; }
    [Rva(0x6ad3890)] [Visual] public static AsyncResource LoadAsync(string path) { return default; }
    [Visual] public static void LoadAsync<T>(string path, Action<bool, T> cb) where T : UnityEngine.Object { }
    [Rva(0x6ad3730)] [Visual] public static void LoadAsync(string path, Action<bool, UnityEngine.Object> cb) { }
    [Visual] public static T[] LoadAll<T>(string path) where T : UnityEngine.Object { return default; }
    [Rva(0x6ad35f0)] [Visual] public static UnityEngine.Object[] LoadAll(string path) { return default; }
    [Visual] public static bool TryLoadAsset<T>(string path, out T obj) where T : UnityEngine.Object { obj = default; return default; }
    [Visual] public static bool TryLoadAsset<T>(string path, out UnityEngine.Object obj) { obj = default; return default; }
    [Rva(0x6ad4290)] [Visual] public static void UnloadAsset(UnityEngine.Object obj) { }
    [Rva(0x6ad4150)] [Visual] public static void UnloadAssetByInstanceId(int instanceId) { }
    [Rva(0x6ad3110)] [Visual] public static bool CheckExists(string path) { return default; }
    [Rva(0x6ad39d0)] [Visual] public static AsyncOperation LoadSceneAsync(string sceneName, UnityEngine.SceneManagement.LoadSceneMode mode) { return default; }
    [Rva(0x6ad3b30)] [Visual] public static void LoadScene(string sceneName, UnityEngine.SceneManagement.LoadSceneMode mode) { }
    [Rva(0x6ad43d0)] [Visual] public static void UnloadScene(string sceneName, bool forceUnloadEvenUsed) { }
    [Rva(0x6ad4530)] [Visual] public static AsyncOperation UnloadUnusedAssets() { return default; }
    [Rva(0x6ad40e0)] [Visual] public static IEnumerator UnloadAllAssets(bool forceUnloadEvenUsed) { return default; }
    [Rva(0x6ad4050)] [Visual] public static IEnumerator UnloadAllAssetsExcept(string[] excludedPrefixes, bool forceUnloadEvenUsed) { return default; }
    [Rva(0x6ad3f10)] [Visual] public static void RegisterListener(IResourceListener listener) { }
    [Rva(0x6ad4650)] [Visual] public static void UnregisterListener(IResourceListener listener) { }
    [Rva(0x6ad3dd0)] [Visual] public static void MarkAssetInvalid(string resPath) { }
    [Rva(0x6ad32e0)] [Visual] public static string GenerateAssetFullPath(string resPath, out bool isStreaming) { isStreaming = default; return default; }
}
