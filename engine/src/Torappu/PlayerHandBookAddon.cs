using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerHandBookAddon
{
    public Dictionary<string, GetInfo> stage;
    public Dictionary<string, GetInfo> story;

    [Rva(0x225af90)] public PlayerHandBookAddon() { throw new NoImpl(0x225af90); }

    public partial class GetInfo
    {
        public long fts;
        public long rts;

        [Rva(0x2249ff0)] public GetInfo() { throw new NoImpl(0x2249ff0); }
    }
}
