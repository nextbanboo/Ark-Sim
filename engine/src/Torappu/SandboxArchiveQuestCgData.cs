using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxArchiveQuestCgData
{
    public string cgId;
    public string cgTitle;
    public string cgDesc;
    public string cgPath;

    [Rva(0x52acc0)] public SandboxArchiveQuestCgData() { }
}
