using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface IUndefinable
{
    bool isDefined { get; }
    object GetValue();
}
