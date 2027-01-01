using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IMultiSceneHolder
{
    void ProcessMapDataBeforeMapInit(MapData mapData);
    IEnumerator DoSubSceneLoad();
    IEnumerable<LevelData> GetPreloadLevelData();
    void ProcessMainLevelData(ref LevelData mainLevel);
    void OnMainSceneLoaded(AsyncOperation obj);
}
