using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct1VHalfIdleActivity
    {
        public int coin;
        public Act1VHalfIdleTroop troop;
        public Dictionary<string, StageInfo> stage;
        public SettleStageInfo settleInfo;
        public ProductionInfo production;
        public RecruitInfo recruit;
        public Milestone milestone;
        public Dictionary<string, int> inventory;
        public TechTree tech;
        public bool globalBan;

        [Rva(0x224d850)] public PlayerAct1VHalfIdleActivity() { throw new NoImpl(0x224d850); }

        public enum BossState
        {
            NO_APPEAR = 0,
            NO_KILL = 1,
            KILL = 2,
        }

        public partial class StageInfo
        {
            public Dictionary<string, int> rate;
            public BossState bossState;

            [Rva(0x52acc0)] public StageInfo() { }
        }

        public partial class SettleStageInfo
        {
            public Dictionary<string, int> rate;
            public BossState bossState;
            public string stageId;
            public int progress;

            [Rva(0x52acc0)] public SettleStageInfo() { }
        }

        public partial class ProductionInfo
        {
            public ListDict<string, int> rate;
            public ListDict<string, int> product;
            public long refreshTs;
            public long harvestTs;

            [Rva(0x52acc0)] public ProductionInfo() { }
        }

        public partial class Act1VHalfIdleTroop
        {
            public Dictionary<string, Act1VHalfIdleCharData> chars;
            public List<string> trap;
            public List<string> npc;
            public List<SharedCharData> assist;
            public bool extraAssist;

            [Rva(0x2246060)] public Act1VHalfIdleTroop() { throw new NoImpl(0x2246060); }
        }

        public partial class Act1VHalfIdleCharData
        {
            public int instId;
            public string charId;
            public int level;
            public int skillLvlWithSpec;
            public int evolvePhase;
            public bool isAssist;
            public string defaultSkillId;
            public string defaultEquipId;

            [Rva(0x52acc0)] public Act1VHalfIdleCharData() { }
        }

        public partial class RecruitInfo
        {
            public Dictionary<string, List<string>> poolGain;
            public Dictionary<string, int> poolTimes;

            [Rva(0x52acc0)] public RecruitInfo() { }
        }

        public partial class Milestone
        {
            public int point;
            public List<string> got;

            [Rva(0x52acc0)] public Milestone() { }
        }

        public partial class TechTree
        {
            public List<string> unlock;

            [Rva(0x52acc0)] public TechTree() { }
        }
    }
}
