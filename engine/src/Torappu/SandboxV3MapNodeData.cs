using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3MapNodeData
{
    public string nodeId;
    public SandboxV3NodeType nodeType;
    public string stageId;
    public string zoneId;
    public string frontNodeId;
    public List<string> unlockTileIdList;
    public SandboxV3MapGridPos gridPos;
    public string onTileId;
    public int height;

    [Rva(0x52acc0)] public SandboxV3MapNodeData() { }
}
