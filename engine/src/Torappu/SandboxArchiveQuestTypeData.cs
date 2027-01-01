using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxArchiveQuestTypeData
{
    public SandboxArchiveQuestType type;
    public string name;
    public string iconId;

    [Rva(0x52acc0)] public SandboxArchiveQuestTypeData() { }
}
