using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

/// <summary>生息演算的资源点。只给 is/as 判断用，里面的逻辑不翻</summary>
public partial class SandboxResTrap : Trap
{
    public int m_maxStockCount;
    public int m_curStockCount;
}
