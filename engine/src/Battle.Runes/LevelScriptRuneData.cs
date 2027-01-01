using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes;

public partial class LevelScriptRuneData
{
    public string key;
    public List<Torappu.Battle.LevelScript.ParamKeyValue> paramList;

    [Rva(0x52acc0)] public LevelScriptRuneData() { }
}
