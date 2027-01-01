using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine.Pool;

public partial interface IObjectPool<T> where T : class
{
    void Release(T element);
}
