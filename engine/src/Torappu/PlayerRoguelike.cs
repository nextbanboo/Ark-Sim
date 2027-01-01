using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelike
{
    public CurrentData current;
    public StableData stable;

    [Rva(0x225dcf0)] public PlayerRoguelike() { throw new NoImpl(0x225dcf0); }

    public partial class CurrentData
    {
        public PlayerRoguelikeStatus status;
        public PlayerRoguelikeInitialReward initialRewards;
        public PlayerRoguelikeDungeon map;
        public Dictionary<string, PlayerRoguelikeItem> inventory;
        public Dictionary<string, PlayerRoguelikeCharacter> chars;
        public PlayerRoguelikeRecord record;

        [Rva(0x2248440)] public CurrentData() { throw new NoImpl(0x2248440); }
    }

    public partial class StableData
    {
        public Dictionary<string, int> outBuff;
        public Dictionary<string, RelicRecord> relic;
        public Dictionary<string, StageRecord> stages;
        public Dictionary<string, EndingRecord> ending;
        public Dictionary<string, ModeRecord> mode;
        public StatsRecords stats;

        [Rva(0x22640f0)] public StableData() { throw new NoImpl(0x22640f0); }

        public partial class RelicRecord
        {
            public long uts;
            public int cnt;

            [Rva(0x52acc0)] public RelicRecord() { }
        }

        public partial class StageRecord
        {
            public int count;

            [Rva(0x52acc0)] public StageRecord() { }
        }

        public partial class EndingRecord
        {
            public int cnt;
            public Dictionary<string, int> initialRelic;

            [Rva(0x2249940)] public EndingRecord() { throw new NoImpl(0x2249940); }
        }

        public partial class ModeRecord
        {
            public int uts;
            public int cnt;

            [Rva(0x52acc0)] public ModeRecord() { }
        }

        public partial class StatsRecords
        {
            public int complete_battle;
            public int cost_hp;
            public int recruit_char;
            public int into_node_nobattle;
            public int shop_cost_gold;
            public int upgrade_char;
            public Dictionary<string, int> enemy_kill;
            public Dictionary<string, int> gain_resource;
            public Dictionary<string, int> scene_count;
            public Dictionary<string, int> choice_count;

            [Rva(0x2264550)] public StatsRecords() { throw new NoImpl(0x2264550); }
        }
    }
}
