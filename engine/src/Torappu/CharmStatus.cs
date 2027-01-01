using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharmStatus
{
    public Dictionary<string, int> charms;
    public List<string> squad;

    [Rva(0x22475a0)] public CharmStatus() { throw new NoImpl(0x22475a0); }
}
