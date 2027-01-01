using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface ISingletonMonoHost
{
    TSingleton GetOrCreateSingleton<TSingleton, THost>(Func<TSingleton> creator) where TSingleton : class where THost : SingletonMonoBehaviour<THost>, ISingletonMonoHost;
}
