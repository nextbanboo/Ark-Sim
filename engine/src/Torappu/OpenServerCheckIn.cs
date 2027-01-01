using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class OpenServerCheckIn
{
    public bool isAvailable;
    public List<bool> history;

    [Rva(0x52acc0)] public OpenServerCheckIn() { }
}
