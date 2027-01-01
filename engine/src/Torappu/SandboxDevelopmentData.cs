using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxDevelopmentData
{
    public string techId;
    public SandboxDevelopmentType techType;
    public int positionX;
    public int positionY;
    public string frontNodeId;
    public List<string> nextNodeIds;
    public int limitBaseLevel;
    public int tokenCost;
    public string techName;
    public string techIconId;
    public string nodeTitle;
    public string rawDesc;
    public bool canBuffReserch;

    [Rva(0x52acc0)] public SandboxDevelopmentData() { }
}
