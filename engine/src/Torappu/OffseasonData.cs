using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class OffseasonData
{
    public string offseasonId;
    public string versionId;
    public OffseasonConstData offseasonConstData;

    [Rva(0x237f110)] public OffseasonData() { throw new NoImpl(0x237f110); }
}
