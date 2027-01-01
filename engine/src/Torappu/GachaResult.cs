using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class GachaResult
{
    public int charInstId;
    public string charId;
    public bool isNew;
    public ItemBundle[] itemGet;
    public PotentialInfo potent;

    [Rva(0x52acc0)] public GachaResult() { }

    public partial class PotentialInfo
    {
        public int delta;
        public int now;

        [Rva(0x52acc0)] public PotentialInfo() { }
    }
}
