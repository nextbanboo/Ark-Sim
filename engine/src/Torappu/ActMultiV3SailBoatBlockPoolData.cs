using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3SailBoatBlockPoolData : IItemWithWeight
{
    public string blockPool;
    public string blockId;
    public ActMultiV3BlockDirType startDirType;
    public ActMultiV3BlockDirType endDirType;
    public int weight;

    public float weightValue
    {
        [Rva(0x236e390)] get { throw new NoImpl(0x236e390); }
    }
    [Rva(0x52acc0)] public ActMultiV3SailBoatBlockPoolData() { }
}
