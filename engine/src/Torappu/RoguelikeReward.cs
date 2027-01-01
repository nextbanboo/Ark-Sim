using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RoguelikeReward
{
    public string index;
    public List<RoguelikeItemBundle> items;
    public bool done;
    public bool exDrop;
    public string exDropSrc;

    [Rva(0x24770f0)] public RoguelikeReward() { throw new NoImpl(0x24770f0); }
}
