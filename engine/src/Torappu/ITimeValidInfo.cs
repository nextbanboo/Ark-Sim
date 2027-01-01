using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface ITimeValidInfo
{
    long GetStartTs();
    long GetEndTs();
}
