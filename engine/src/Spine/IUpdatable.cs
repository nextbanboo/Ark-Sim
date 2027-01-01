using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial interface IUpdatable
{
    bool Active { get; }
    void Update();
}
