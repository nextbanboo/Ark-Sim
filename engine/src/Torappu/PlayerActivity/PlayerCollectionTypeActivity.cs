using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerCollectionTypeActivity
    {
        public Dictionary<string, int> point;
        public Dictionary<string, PlayerCollectionInfo> history;

        [Rva(0x2254180)] public PlayerCollectionTypeActivity() { throw new NoImpl(0x2254180); }

        public partial class PlayerCollectionInfo
        {
            public string ts;

            [Rva(0x52acc0)] public PlayerCollectionInfo() { }
        }
    }
}
