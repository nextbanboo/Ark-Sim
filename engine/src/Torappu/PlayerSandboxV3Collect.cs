using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3Collect
{
    public Pending pending;
    public Complete complete;

    [Rva(0x52acc0)] public PlayerSandboxV3Collect() { }

    public partial class Pending
    {
        public Dictionary<string, List<int>> achievement;

        [Rva(0x52acc0)] public Pending() { }
    }

    public partial class Complete
    {
        public List<string> achievement;
        public List<string> quest;
        public List<string> music;

        [Rva(0x52acc0)] public Complete() { }
    }
}
