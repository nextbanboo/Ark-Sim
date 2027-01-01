using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.GameCity;

public partial class GameCityModeBattleData
{
    [Rva(0xb75920)] public GameCityModeBattleData() { }

    public partial class GameCityInput
    {
        public ActArcadeData.SubModeType subModeType;

        [Rva(0xb758c0)] public GameCityInput() { }
    }

    public partial class GameCityArcgachaObjectData : IItemWithWeight
    {
        public string tokenKey;
        public int maxCnt;
        public int weight;

        public float weightValue
        {
            [Rva(0xb758b0)] get { throw new NoImpl(0xb758b0); }
        }
        [Rva(0x52acc0)] public GameCityArcgachaObjectData() { }
    }
}
