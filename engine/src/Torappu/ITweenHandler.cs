using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface ITweenHandler
{
    bool IsActive();
    void Kill(bool complete);
}
