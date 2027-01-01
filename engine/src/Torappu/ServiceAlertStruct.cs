using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct ServiceAlertStruct
{
    public string text;
    public string[] param;

    [Rva(0x21570d0)] public override string ToString() { throw new NoImpl(0x21570d0); }
}
