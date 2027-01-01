using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerDeepSea
{
    public Dictionary<string, PlaceStatus> places;
    public Dictionary<string, NodeStatus> nodes;
    public Dictionary<string, List<ChoiceStatus>> choices;
    public Dictionary<string, ReadStatus> events;
    public Dictionary<string, TreasureStatus> treasures;
    public Dictionary<string, ReadStatus> stories;
    public Dictionary<string, TechData> techTrees;
    public Dictionary<string, List<string>> logs;

    [Rva(0x2259a50)] public PlayerDeepSea() { throw new NoImpl(0x2259a50); }

    public enum PlaceStatus
    {
        INVISIBLE = 0,
        UNKNOWN = 1,
        DISCOVERED = 2,
    }

    public enum NodeStatus
    {
        LOCKED = 0,
        UNLOCK = 1,
        TRIGGERED = 2,
    }

    public enum ChoiceStatus
    {
        LOCKED = 0,
        UNLOCK = 1,
        SELECTED = 2,
    }

    public enum ReadStatus
    {
        UNREAD = 0,
        READ = 1,
    }

    public enum TreasureStatus
    {
        NOTGOT = 0,
        GOT = 1,
    }

    public enum TechStatus
    {
        LOCKED = 0,
        UNLOCK = 1,
        ACTIVED = 2,
    }

    public partial class TechData
    {
        public TechStatus state;
        public string branch;

        [Rva(0x52acc0)] public TechData() { }
    }
}
