using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2ExpeditionData
{
    public string expeditionId;
    public string desc;
    public string effectDesc;
    public int costAction;
    public int costDrink;
    public int charCnt;
    public ProfessionCategory profession;
    public List<ProfessionID> professions;
    public int minEliteRank;
    public int duration;

    [Rva(0x52acc0)] public SandboxV2ExpeditionData() { }
}
