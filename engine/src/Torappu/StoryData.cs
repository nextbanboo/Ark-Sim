using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class StoryData
{
    public string id;
    public bool needCommit;
    public bool repeatable;
    public bool disabled;
    public bool videoResource;
    public Trigger trigger;
    public Condition condition;
    public int setProgress;
    public string[] setFlags;
    public ItemBundle[] completedRewards;
    public bool forceOmitCommit;

    [Rva(0x26a3110)] public bool CheckNeedCommit() { throw new NoImpl(0x26a3110); }
    [Rva(0x26a30a0)] public bool CheckCommittedOrDontNeedCommit() { throw new NoImpl(0x26a30a0); }
    [Rva(0x26a32d0)] public bool NeedTrig(Trigger.TriggerType type, string key) { throw new NoImpl(0x26a32d0); }
    [Rva(0x26a3200)] public bool NeedTrigWithoutCheckTrigger(bool forceRepeatableAndIgnoreStageCond) { throw new NoImpl(0x26a3200); }
    [Rva(0x26a3130)] public bool NeedTrigCanIgnoreStageCond(bool IgnoreStageCond) { throw new NoImpl(0x26a3130); }
    [Rva(0x26a33b0)] public StoryData() { throw new NoImpl(0x26a33b0); }

    public partial struct Trigger
    {
        public const int TRIGGER_TYPE_NUM = 12;
        public TriggerType type;
        public string key;
        public bool useRegex;
        public System.Text.RegularExpressions.Regex m_regex;

        [Rva(0x26a3a10)] public bool Check(TriggerType type, string key) { throw new NoImpl(0x26a3a10); }
        [Rva(0x26a3b20)] public void Normalize() { throw new NoImpl(0x26a3b20); }

        public enum TriggerType
        {
            GAME_START = 0,
            BEFORE_BATTLE = 1,
            AFTER_BATTLE = 2,
            SWITCH_TO_SCENE = 3,
            PAGE_LOADED = 4,
            STORY_FINISH = 5,
            CUSTOM_OPERATION = 6,
            STORY_FINISH_OR_PAGE_LOADED = 7,
            ACTIVITY_LOADED = 8,
            ACTIVITY_ANNOUNCE = 9,
            CRISIS_SEASON_LOADED = 10,
            STORY_FINISH_OR_CUSTOM_OPERATION = 11,
            E_NUM = 12,
        }
    }

    public partial class Condition
    {
        public int minProgress;
        public int maxProgress;
        public int minPlayerLevel;
        public string[] requiredFlags;
        public string[] excludedFlags;
        public StageCondition[] requiredStages;

        [Rva(0x269ae20)] public bool Check(PlayerDataModel model, bool ignoreStageCond) { throw new NoImpl(0x269ae20); }
        [Rva(0x269b0a0)] public Condition() { throw new NoImpl(0x269b0a0); }

        public partial class StageCondition
        {
            public string stageId;
            public PlayerStageState minState;
            public PlayerStageState maxState;

            [Rva(0x26a1590)] public StageCondition() { throw new NoImpl(0x26a1590); }
            [Rva(0x26a1530)] public StageCondition(string stageId, PlayerStageState minState, PlayerStageState maxState) { throw new NoImpl(0x26a1530); }
        }
    }
}
