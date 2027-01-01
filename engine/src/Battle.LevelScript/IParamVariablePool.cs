using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial interface IParamVariablePool
{
    ParamVariable AllocateFromMainPool();
    void RecycleFromMainPool(ParamVariable variable);
}
