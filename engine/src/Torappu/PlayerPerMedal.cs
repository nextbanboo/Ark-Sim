using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerPerMedal
{
    public string id;
    public List<int[]> val;
    public long fts;
    public long rts;
    public string reward;

    [Rva(0x225c9b0)] public PlayerPerMedal() { throw new NoImpl(0x225c9b0); }
}
