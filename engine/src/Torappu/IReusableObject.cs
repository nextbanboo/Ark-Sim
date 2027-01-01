using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface IReusableObject : Torappu.ObjectPool.IReusable, IPtrObject
{
}
