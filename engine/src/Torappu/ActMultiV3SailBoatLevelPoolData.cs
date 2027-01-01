using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3SailBoatLevelPoolData
{
    public string stageId;
    public string startBlockPool;
    public string midBlockPool;
    public string endBlockPool;

    [Rva(0x52acc0)] public ActMultiV3SailBoatLevelPoolData() { }
}
