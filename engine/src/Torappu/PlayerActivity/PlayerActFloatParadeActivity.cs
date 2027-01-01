using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerActFloatParadeActivity
    {
        public int day;
        public bool canRaffle;
        public Result result;

        [Rva(0x52acc0)] public PlayerActFloatParadeActivity() { }

        public partial class Result
        {
            public int strategy;
            public string eventId;

            [Rva(0x52acc0)] public Result() { }
        }
    }
}
