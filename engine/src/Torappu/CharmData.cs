using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharmData
{
    public List<CharmItemData> charmList;

    [Rva(0x24674b0)] public CharmData() { throw new NoImpl(0x24674b0); }
}
