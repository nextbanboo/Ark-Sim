using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class ExtraBuildConditionUtil
{
    public static Dictionary<int, List<ExtraBuildConditionNode>> s_dynamicConditionMap;

    static ExtraBuildConditionUtil() { } // .cctor 0x613020：静态数据从原版内存导入
}
