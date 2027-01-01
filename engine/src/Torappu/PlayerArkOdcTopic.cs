using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerArkOdcTopic
{
    public Dictionary<string, int> varSeqs;
    public Dictionary<string, int> rewards;
    public Position position;

    [Rva(0x52acc0)] public PlayerArkOdcTopic() { }

    public partial class Position
    {
        public float x;
        public float y;
        public float z;

        [Rva(0x52acc0)] public Position() { }
    }
}
