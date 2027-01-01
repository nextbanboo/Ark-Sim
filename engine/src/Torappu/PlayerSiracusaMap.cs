using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSiracusaMap
{
    public string select;
    public Dictionary<string, CharCard> card;
    public Opera opera;
    public Dictionary<string, int> area;

    [Rva(0x225f730)] public PlayerSiracusaMap() { throw new NoImpl(0x225f730); }

    public enum CharCardItemEnum
    {
        NONE = 0,
        UNUSED = 1,
        USED = 2,
    }

    public enum StateEnum
    {
        NONE = 0,
        DOING = 1,
        COMPLETED = 2,
    }

    public enum CharCardStatus
    {
        NONE = 0,
        NEW = 1,
        DOING = 2,
        COMPLETED = 3,
    }

    public enum TaskRingStatus
    {
        NONE = 0,
        DOING = 1,
        TAKE_REWARD = 2,
        COMPLETED = 3,
    }

    public enum OperaState
    {
        UNRELEASED = 0,
        RELEASE = 1,
        RELEASED = 2,
    }

    public partial class BattleProgress
    {
        public int value;
        public int target;

        [Rva(0x52acc0)] public BattleProgress() { }
    }

    public partial class TaskInfo
    {
        public StateEnum state;
        public List<string> option;
        public BattleProgress progress;

        [Rva(0x22655d0)] public TaskInfo() { throw new NoImpl(0x22655d0); }
    }

    public partial class TaskRing
    {
        public Dictionary<string, TaskInfo> task;
        public TaskRingStatus state;

        [Rva(0x2265690)] public TaskRing() { throw new NoImpl(0x2265690); }
    }

    public partial class CharCard
    {
        public Dictionary<string, CharCardItemEnum> item;
        public Dictionary<string, TaskRing> taskRing;
        public CharCardStatus state;

        [Rva(0x2247330)] public CharCard() { throw new NoImpl(0x2247330); }
    }

    public partial class Opera
    {
        public int total;
        public string show;
        public Dictionary<string, OperaState> release;
        public Dictionary<string, string> like;

        [Rva(0x224c250)] public Opera() { throw new NoImpl(0x224c250); }
    }
}
