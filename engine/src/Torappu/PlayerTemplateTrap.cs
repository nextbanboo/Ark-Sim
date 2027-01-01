using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerTemplateTrap
{
    public Dictionary<string, Domin> domains;

    [Rva(0x2260ad0)] public PlayerTemplateTrap() { throw new NoImpl(0x2260ad0); }

    public partial class Trap
    {
        public int count;

        [Rva(0x52acc0)] public Trap() { }
    }

    public partial class Domin
    {
        public Dictionary<string, Trap> traps;
        public List<string> squad;

        [Rva(0x2249440)] public Domin() { throw new NoImpl(0x2249440); }
    }
}
