using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3SailBoatBlockInfoData
{
    public string blockId;
    public string blockLevelId;
    public ActMultiV3BlockDirType startDirType;
    public ActMultiV3BlockDirType endDirType;
    public ActMultiV3BlockType blockType;

    [Rva(0x52acc0)] public ActMultiV3SailBoatBlockInfoData() { }
}
