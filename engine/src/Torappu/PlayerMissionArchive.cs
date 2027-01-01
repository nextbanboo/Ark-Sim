using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerMissionArchive
{
    public bool entryOpen;
    public bool entryRewardClaimed;
    public Dictionary<string, PlayerMissionArchiveNodeState> nodes;

    [Rva(0x225bb80)] public PlayerMissionArchive() { throw new NoImpl(0x225bb80); }
}
