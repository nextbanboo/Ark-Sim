using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2EventChoiceData
{
    public string choiceId;
    public SandboxV2EventChoiceType type;
    public int costAction;
    public string title;
    public string desc;
    public string expeditionId;

    [Rva(0x52acc0)] public SandboxV2EventChoiceData() { }
}
