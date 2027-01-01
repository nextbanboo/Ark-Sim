using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRetro
{
    public int coin;
    public bool supplement;
    public Dictionary<string, PlayerRetroBlock> block;
    public Dictionary<string, Dictionary<string, bool>> trail;
    public List<string> rewardPerm;

    [Rva(0x225cf40)] public PlayerRetro() { throw new NoImpl(0x225cf40); }
}
