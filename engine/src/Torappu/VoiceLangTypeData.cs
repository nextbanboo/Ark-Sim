using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class VoiceLangTypeData
{
    public string name;
    public VoiceLangGroupType groupType;

    [Rva(0x52acc0)] public VoiceLangTypeData() { }
}
