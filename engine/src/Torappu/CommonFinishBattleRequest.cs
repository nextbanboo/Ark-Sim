using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public abstract partial class CommonFinishBattleRequest
{
    public string data;
    public BattleDataInRequest battleData;

    [Rva(0x52acc0)] public CommonFinishBattleRequest() { }

    public partial class BattleDataInternal
    {
        public string isCheat;
        public long completeTime;

        [Rva(0x52acc0)] public BattleDataInternal() { }
    }

    public partial class BattleDataInRequest : BattleDataInternal
    {
        public Dictionary<string, string> stats;

        [Rva(0x214c460)] public BattleDataInRequest() { throw new NoImpl(0x214c460); }
    }

    public partial class BattleData : BattleDataInternal
    {
        public Torappu.Battle.BattleLogger.BattleStats stats;

        [Rva(0x214c4f0)] public static IEnumerator TouchForCacheType() { throw new NoImpl(0x214c4f0); }
        [Rva(0x52acc0)] public BattleData() { }
    }
}
