using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial interface IParam : IParamBindable
{
    public const int PARAM_DEFAULT = -1;
    public const int PARAM_SOURCE_CONST = 0;
    public const int PARAM_SOURCE_GETTER = 1;
    public const int PARAM_SOURCE_TEMP = 100;

}
