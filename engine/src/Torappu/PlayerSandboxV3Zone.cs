using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3Zone
{
    public Defend defend;

    [Rva(0x52acc0)] public PlayerSandboxV3Zone() { }

    public partial class Defend
    {
        public int main;
        public List<int> sub;

        [Rva(0x52acc0)] public Defend() { }
    }
}
