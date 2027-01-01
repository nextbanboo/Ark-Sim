using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ModeData
{
    public string modeId;
    public string modeName;
    public int sortId;
    public string modeDescription;
    public string modeDescriptionDetail;
    public float difficultyFactor;
    public List<string> runeIdList;

    [Rva(0x52acc0)] public SandboxV3ModeData() { }
}
