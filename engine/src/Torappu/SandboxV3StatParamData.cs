using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3StatParamData
{
    public string statId;
    public List<SandboxV3ProsParam> prosParams;
    public ListDict<int, float> aesthParams;

    [Rva(0x2579f00)] public SandboxV3StatParamData() { throw new NoImpl(0x2579f00); }
}
