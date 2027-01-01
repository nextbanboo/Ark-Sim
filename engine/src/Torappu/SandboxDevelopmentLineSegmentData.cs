using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxDevelopmentLineSegmentData
{
    public string fromNodeId;
    public List<string> passingNodeIds;
    public int fromAxisPosX;
    public int fromAxisPosY;
    public int toAxisPosX;
    public int toAxisPosY;
    public SandboxDevelopmentLineStyle lineStyle;
    public int unlockBasementLevel;

    [Rva(0x52acc0)] public SandboxDevelopmentLineSegmentData() { }
}
