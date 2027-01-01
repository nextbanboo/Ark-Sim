using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IPhysicObject
{
    void OnPhysicObjectInit();
    void OnPhysicObjectRecycle();
    void OnAfterPhysicSimulate(float fixedDeltaTime);
}
