using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public partial struct ConverterInput
{
    public string text;
    public byte[] bytes;

    [Rva(0x3ed8300)] public static ConverterInput Create(TextAsset value) { throw new NoImpl(0x3ed8300); }
}
