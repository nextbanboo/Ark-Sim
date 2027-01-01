using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface IManagedAdditiveScene
{
    string sceneAssetPath { get; }
    void OnSceneLoaded();
    void OnSceneUnloaded(bool bySceneTrans);
}
