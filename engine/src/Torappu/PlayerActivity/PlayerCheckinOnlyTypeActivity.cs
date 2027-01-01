using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerCheckinOnlyTypeActivity
    {
        public List<int> history;
        public List<string> dynOpt;
        public List<int> extraHistory;

        [Rva(0x2253fa0)] public PlayerCheckinOnlyTypeActivity() { throw new NoImpl(0x2253fa0); }
    }
}
