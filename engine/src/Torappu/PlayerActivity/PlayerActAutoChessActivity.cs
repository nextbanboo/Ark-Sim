using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerActAutoChessActivity
    {
        public PlayerCommonDailyMission dailyMission;
        public MilestoneInfo milestone;

        [Rva(0x224f340)] public PlayerActAutoChessActivity() { throw new NoImpl(0x224f340); }

        public enum AutoChessCharType
        {
            OWN = 0,
            BACK_UP = 1,
            ASSIST_BY_FRIEND = 2,
            DIY = 3,
            PRESET = 4,
        }

        public partial class Mode
        {
            public bool unlock;
            public int completeCnt;
            public bool open;

            [Rva(0x52acc0)] public Mode() { }
        }

        public partial class BandUnlockProgress
        {
            public int value;
            public int target;

            [Rva(0x52acc0)] public BandUnlockProgress() { }
        }

        public partial class BandElem
        {
            public BandUnlockProgress progress;
            public int passCnt;

            [Rva(0x52acc0)] public BandElem() { }
        }

        public partial class AutoChessSquadSlot
        {
            public string chessId;
            public string charId;
            public string tmplId;
            public string diyBackupChessId;
            public string cultivateEffect;
            public string currentEquip;
            public string skin;
            public AutoChessCharType type;
            public int potentialRank;
            public int skillIndex;
            public AutoChessAssistInfo assistInfo;

            [Rva(0x52acc0)] public AutoChessSquadSlot() { }
        }

        public partial class AutoChessAssistInfo
        {
            public string uid;
            public string nickName;
            public string nickNumber;
            public string alias;

            [Rva(0x52acc0)] public AutoChessAssistInfo() { }
        }

        public partial class MatchInfo
        {
            public long bannedUntilTs;

            [Rva(0x52acc0)] public MatchInfo() { }
        }

        public partial class Scene
        {
            public List<string> lastMate;

            [Rva(0x52acc0)] public Scene() { }
        }
    }
}
