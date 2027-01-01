using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RangeDB : Torappu.DB.SimpleKVTable<RangeData, RangeDB>
{
    [Rva(0x2153480)] public override void OnInit() { throw new NoImpl(0x2153480); }
    [Rva(0x2153610)] public RangeDB() { throw new NoImpl(0x2153610); }
}
