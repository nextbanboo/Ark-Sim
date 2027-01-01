using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerGacha
{
    public PlayerNewbeeGachaPool newbee;
    public Dictionary<string, PlayerGachaPool> normal;
    public Dictionary<string, PlayerFreeLimitGacha> limit;
    public Dictionary<string, ListDict<string, Newtonsoft.Json.Linq.JObject>> linkage;
    public Dictionary<string, PlayerAttainGacha> attain;
    public Dictionary<string, PlayerSingleGacha> single;
    public Dictionary<string, PlayerDoubleGacha> doubleGacha;
    public Dictionary<string, PlayerFesClassicGacha> fesClassic;
    public Dictionary<string, PlayerSpecialGacha> special;
    public Dictionary<string, PlayerReturnGacha> backflow;

    [Rva(0x225aa00)] public PlayerGacha() { throw new NoImpl(0x225aa00); }

    public partial class PlayerNewbeeGachaPool
    {
        public bool openFlag;
        public int cnt;
        public string poolId;

        [Rva(0x52acc0)] public PlayerNewbeeGachaPool() { }
    }

    public partial class PlayerGachaPool
    {
        public int cnt;
        public int maxCnt;
        public bool avail;

        [Rva(0x52acc0)] public PlayerGachaPool() { }
    }

    public partial class PlayerFreeLimitGacha
    {
        public int leastFree;
        public int poolCnt;
        public bool recruitedFreeChar;

        [Rva(0x52acc0)] public PlayerFreeLimitGacha() { }
    }

    public partial class PlayerAttainGacha
    {
        public int attain6Count;

        [Rva(0x52acc0)] public PlayerAttainGacha() { }
    }

    public partial class PlayerSingleGacha
    {
        public int cnt;
        public int maxCnt;
        public bool avail;
        public int singleEnsureCnt;
        public bool singleEnsureUse;
        public string singleEnsureChar;

        [Rva(0x52acc0)] public PlayerSingleGacha() { }
    }

    public partial class PlayerDoubleGacha
    {
        public int showCnt;
        public HitCharState hitCharState;
        public string hitCharId;

        [Rva(0x52acc0)] public PlayerDoubleGacha() { }

        public enum HitCharState
        {
            NONE = 0,
            FIRST = 1,
            SECOND = 2,
        }
    }

    public partial class PlayerFesClassicGacha
    {
        public Dictionary<int, List<string>> upChar;

        [Rva(0x225a570)] public PlayerFesClassicGacha() { throw new NoImpl(0x225a570); }
    }

    public partial class PlayerSpecialGacha
    {
        public Dictionary<int, List<string>> upChar;

        [Rva(0x225fed0)] public PlayerSpecialGacha() { throw new NoImpl(0x225fed0); }
    }

    public partial class PlayerReturnGacha
    {
        public Dictionary<int, List<string>> upChar;

        [Rva(0x225d060)] public PlayerReturnGacha() { throw new NoImpl(0x225d060); }
    }
}
