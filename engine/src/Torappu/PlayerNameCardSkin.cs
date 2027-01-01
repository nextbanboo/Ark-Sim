using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerNameCardSkin
{
    public string selected;
    public Dictionary<string, SkinState> state;
    public Dictionary<string, int> tmpl;

    [Rva(0x225c350)] public PlayerNameCardSkin() { throw new NoImpl(0x225c350); }

    public partial class SkinState
    {
        public bool unlock;
        public List<List<int>> progress;
        public long unlockTs;

        [Rva(0x2263b90)] public SkinState() { throw new NoImpl(0x2263b90); }
    }
}
