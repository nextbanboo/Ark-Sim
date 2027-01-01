using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class LevelScenePair
{
    public string levelId;
    public string sceneId;
    public string hookedMapPreviewId;

    [Rva(0x52acc0)] public LevelScenePair() { }
}
