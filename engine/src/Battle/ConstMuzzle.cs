using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ConstMuzzle : MonoBehaviour
{
    public bool _isDirectional;

    [Rva(0x9e6210)] public void Init(Unit host) { throw new NoImpl(0x9e6210); }
    [Rva(0x9e6480)] public ConstMuzzle() { throw new NoImpl(0x9e6480); }
}
