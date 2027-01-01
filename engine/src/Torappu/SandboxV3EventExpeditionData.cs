using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3EventExpeditionData
{
    public string expeditionId;
    public int charCount;
    public ProfessionCategory requiredProfession;
    public int minEliteRank;

    [Rva(0x52acc0)] public SandboxV3EventExpeditionData() { }
}
