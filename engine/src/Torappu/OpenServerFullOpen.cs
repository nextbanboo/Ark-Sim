using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class OpenServerFullOpen
{
    public bool isAvailable;
    public long startTs;
    public bool today;
    public int remain;

    [Rva(0x52acc0)] public OpenServerFullOpen() { }
}
