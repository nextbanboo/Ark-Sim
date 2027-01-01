using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public abstract partial class ActArkHubModuleBaseData
{
    public abstract ActArkHubModuleType moduleType { get; }
    [Rva(0x52acc0)] public ActArkHubModuleBaseData() { }
}
