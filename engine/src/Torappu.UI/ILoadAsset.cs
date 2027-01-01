using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.UI;

public partial interface ILoadAsset
{
    T LoadAsset<T>(string path) where T : UnityEngine.Object;
    UnityEngine.Object LoadAsset(string path);
    void UnloadAsset(UnityEngine.Object asset);
}
