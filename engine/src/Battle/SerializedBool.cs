using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SerializedBool
{
    public bool isDefined;
    public bool value;

    [Rva(0x6195c0)] public static implicit operator bool?(SerializedBool sBool) { throw new NoImpl(0x6195c0); }
    [Rva(0x52acc0)] public SerializedBool() { }
}
