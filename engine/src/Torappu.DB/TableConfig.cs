using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public partial class TableConfig
{
    public bool loadFromResource;
    public string assetPath;
    public TextAsset textAsset;
    public ConverterFactory.ConverterType convertType;

    public bool fromResource
    {
        [Rva(0x5244c0)] get { return loadFromResource; }
    }
    [Rva(0x225c340)] public TableConfig() { throw new NoImpl(0x225c340); }
}
