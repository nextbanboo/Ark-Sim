using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxFoodMatData
{
    public string id;
    public SandboxFoodMatType type;
    public SandboxFoodAttribute attribute;
    public SandboxFoodVariantType variantType;
    public int bonusDuration;
    public string buffDesc;
    public int sortId;

    [Rva(0x236cb00)] public bool ShouldSerializeattribute() { throw new NoImpl(0x236cb00); }
    [Rva(0x2574aa0)] public bool ShouldSerializevariantType() { throw new NoImpl(0x2574aa0); }
    [Rva(0x2574a90)] public bool ShouldSerializebonusDuration() { throw new NoImpl(0x2574a90); }
    [Rva(0x2372b80)] public bool ShouldSerializebuffDesc() { throw new NoImpl(0x2372b80); }
    [Rva(0x52acc0)] public SandboxFoodMatData() { }
}
