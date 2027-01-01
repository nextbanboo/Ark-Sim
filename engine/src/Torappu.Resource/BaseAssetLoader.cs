using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Resource;

public partial class BaseAssetLoader : IDisposable
{
    public const int DEFAULT_GROUP = 0;
    public Dictionary<string, UnityEngine.Object> m_pathToAsset;
    public AssetGroupRecord m_groupRecord;
    public Dictionary<int, AssetWrapper> m_loadedAssets;
    public UnloadManager m_unloadManager;
    public bool m_isInited;
    public static BaseAssetLoader s_baseAssetLoader;

    public static BaseAssetLoader instanceOrNull
    {
        [Rva(0x6ac6190)] [Visual] get { return default; }
    }
    public bool disableDelayedUnload { get; set; }
    [Rva(0x6ac5f40)] [Visual] public BaseAssetLoader() { }
    [Rva(0x6ac5290)] [Visual] public static void PolicyOnly_CreateInstance() { }
    [Rva(0x6ac5350)] [Visual] public static void PolicyOnly_DestroyInstance() { }
    [Visual] public T LoadAsset<T>(string path) where T : UnityEngine.Object { return default; }
    [Visual] public T LoadAsset<T>(string path, int group) where T : UnityEngine.Object { return default; }
    [Visual] public T _LoadAsset<T>(string path, int group) where T : UnityEngine.Object { return default; }
    [Visual] public bool TryLoad<T>(string path, out T obj, int group) where T : UnityEngine.Object { obj = default; return default; }
    [Rva(0x6ac53e0)] [Visual] public bool TryLoad(string path, out UnityEngine.Object obj, int group) { obj = default; return default; }
    [Rva(0x6ac5ac0)] [Visual] public void _OnAssetLoaded(string path, UnityEngine.Object asset, int group) { }
    [Rva(0x6ac5820)] [Visual] public void UnloadAsset(UnityEngine.Object asset, int group) { }
    [Rva(0x6ac5510)] [Visual] public void UnloadAssetGroup(int group) { }
    [Rva(0x6ac4ff0)] [Visual] public void Legacy_RemoveAsset(string path) { }
    [Rva(0x6ac4e20)] [Visual] public void ForceUnloadPending() { }
    [Rva(0x6ac51d0)] [Visual] public void NotifyCurrentTime(long curTs) { }
    [Rva(0x6ac58d0)] [Visual] public void _InitIfNot() { }
    [Visual] public static Hypergryph.ToolKits.GenericPool<List<T>>.Ref GetPoolListRef<T>() { return default; }
    [Rva(0x6ac4c50)] [Visual] public void Dispose() { }
    [Rva(0x6ac4bf0)] [Visual] public EditorInterface CreateEditorInterface() { return default; }

    public partial class AssetWrapper {
    } // Empty shell: not translated

    public partial class AssetGroupRecord {
    } // Empty shell: not translated

    public partial class UnloadManager {
    } // Empty shell: not translated

    public partial interface IAssets
    {
        T LoadAsset<T>(string path) where T : UnityEngine.Object;
    }

    public partial class Assets : IAssets, Torappu.UI.ILoadAsset
    {
        public int m_groupId;

        [Rva(0x6ac4870)] [Visual] public Assets() { }
        [Rva(0x6ac4520)] [Visual] public static Assets Create(int groupId) { return default; }
        [Visual] public T LoadAsset<T>(string path) where T : UnityEngine.Object { return default; }
        [Rva(0x6ac4650)] [Visual] public UnityEngine.Object LoadAsset(string path) { return default; }
        [Visual] public bool TryLoadAsset<T>(string path, out T obj) where T : UnityEngine.Object { obj = default; return default; }
        [Rva(0x6ac46e0)] [Visual] public void UnloadAsset(UnityEngine.Object asset) { }
        [Rva(0x6ac47b0)] [Visual] public void UnloadAssets() { }
    }

    public partial class EditorInterface {
    } // Empty shell: not translated
}
