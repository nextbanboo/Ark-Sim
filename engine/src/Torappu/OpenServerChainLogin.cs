using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class OpenServerChainLogin
{
    public bool isAvailable;
    public int nowIndex;
    public List<bool> history;

    [Rva(0x52acc0)] public OpenServerChainLogin() { }
}
