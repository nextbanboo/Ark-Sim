using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public partial class DBOptions : SingletonScriptableObject<DBOptions>
{
    public Mode mode;
    public ConverterFactory.ConverterType defaultEncryptType;
    public ConverterFactory.ConverterType excelEncryptType;
    public AbstractTable[] tableAssets;

    [Rva(0x3f0cab0)] public static bool TryLoadDataVersionStr(out string dataVerStr) { throw new NoImpl(0x3f0cab0); }
    [Rva(0x3f0cc70)] public DBOptions() { throw new NoImpl(0x3f0cc70); }

    public enum Mode
    {
        DEVELOPMENT = 0,
        PRODUCTION = 1,
    }
}
