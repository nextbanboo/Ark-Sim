using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class AssetBundle : Object
{
    public bool isStreamedSceneAssetBundle
    {
        [Rva(0x6e8e380)] [Visual] get { return default; }
    }
    [Rva(0x6e8e330)] [Visual] public AssetBundle() { }
    [Rva(0x6e8e1d0)] [Visual] public static AssetBundle LoadFromFile_Internal(string path, uint crc, ulong offset) { return default; }
    [Rva(0x6e8e220)] [Visual] public static AssetBundle LoadFromFile(string path) { return default; }
    [Rva(0x6e8e260)] [Visual] public static AssetBundleCreateRequest LoadFromMemoryAsync_Internal(byte[] binary, uint crc) { return default; }
    [Rva(0x6e8e2a0)] [Visual] public static AssetBundleCreateRequest LoadFromMemoryAsync(byte[] binary) { return default; }
    [Rva(0x6e8e020)] [Visual] public Object LoadAsset(string name) { return default; }
    [Visual] public T LoadAsset<T>(string name) where T : Object { return default; }
    [Rva(0x6e8dec0)] [Visual] public Object LoadAsset(string name, Type type) { return default; }
    [Rva(0x6e8de60)] [Visual] public Object LoadAsset_Internal(string name, Type type) { return default; }
    [Rva(0x6e8d840)] [Visual] public AssetBundleRequest LoadAssetAsync(string name) { return default; }
    [Visual] public AssetBundleRequest LoadAssetAsync<T>(string name) { return default; }
    [Rva(0x6e8d9f0)] [Visual] public AssetBundleRequest LoadAssetAsync(string name, Type type) { return default; }
    [Rva(0x6e8dcd0)] [Visual] public Object[] LoadAssetWithSubAssets(string name) { return default; }
    [Visual] public static T[] ConvertObjects<T>(Object[] rawObjects) where T : Object { return default; }
    [Visual] public T[] LoadAssetWithSubAssets<T>(string name) where T : Object { return default; }
    [Rva(0x6e8dbb0)] [Visual] public Object[] LoadAssetWithSubAssets(string name, Type type) { return default; }
    [Rva(0x6e8d5f0)] [Visual] public Object[] LoadAllAssets() { return default; }
    [Rva(0x6e8d710)] [Visual] public Object[] LoadAllAssets(Type type) { return default; }
    [Rva(0x6e8d7e0)] [Visual] public AssetBundleRequest LoadAssetAsync_Internal(string name, Type type) { return default; }
    [Rva(0x6e8e2e0)] [Visual] public void Unload(bool unloadAllLoadedObjects) { }
    [Rva(0x6e8d5b0)] [Visual] public string[] GetAllScenePaths() { return default; }
    [Rva(0x6e8db50)] [Visual] public Object[] LoadAssetWithSubAssets_Internal(string name, Type type) { return default; }
}
