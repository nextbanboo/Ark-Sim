using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act5FunData
{
    public BattleData battleData;
    public Act5funBasicConst constData;
    public Dictionary<string, Act5FunBasicNpcData> npcData;
    public List<Act5FunSettleRatingData> ratingData;
    public List<Act5FunSettleStreakData> streakData;
    public List<Act5FunSettleSuccessData> successData;

    [Rva(0x23698d0)] public Act5FunData() { throw new NoImpl(0x23698d0); }

    public partial class BattleData
    {
        public Act5funConst battleConstData;
        public Dictionary<string, Act5FunRoundData> roundData;
        public Dictionary<string, Act5FunNpcData> npcData;
        public List<Act5FunNpcSelectorData> npcSelectorData;
        public Dictionary<string, Act5FunChoiceRewardData> choiceRewardData;
        public Dictionary<string, Act5FunEnemyIdMappingData> enemyIdMappingData;
        public List<float> battleStreak;

        [Rva(0x2377660)] public BattleData() { throw new NoImpl(0x2377660); }
    }
}
