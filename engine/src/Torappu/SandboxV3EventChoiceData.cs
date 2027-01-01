using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3EventChoiceData
{
    public string choiceId;
    public string title;
    public string desc;
    public string expeditionId;

    [Rva(0x52acc0)] public SandboxV3EventChoiceData() { }
}
