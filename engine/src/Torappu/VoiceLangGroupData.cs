using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class VoiceLangGroupData
{
    public string name;
    public List<VoiceLangType> members;

    [Rva(0x52acc0)] public VoiceLangGroupData() { }
}
