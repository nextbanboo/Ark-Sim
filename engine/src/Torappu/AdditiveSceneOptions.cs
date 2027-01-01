using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct AdditiveSceneOptions
{
    public float minLoadingTime;
    public bool replaceIfExists;
    public static AdditiveSceneOptions Default;

    static AdditiveSceneOptions() { } // .cctor 0x1ac8b70：静态数据从原版内存导入
}
