using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerMainlineExplore
{
    public PlayerExploreGameContext game;
    public PlayerExploreOuterContext outer;

    [Rva(0x52acc0)] public PlayerMainlineExplore() { }

    public enum DecisionNodeType
    {
        NONE = 0,
        CHECK = 1,
        EVENT = 2,
    }

    public partial class PlayerExploreGameContext
    {
        public PlayerExploreGameContextState state;
        public PlayerExploreGameContextNode node;
        public PlayerExploreGameContextMap map;
        public PlayerExploreGameContextLog log;

        [Rva(0x52acc0)] public PlayerExploreGameContext() { }
    }

    public enum GameState
    {
        NONE = 0,
        WIN = 1,
        FINISH_NODE = 2,
        BLOCKING = 3,
        WAIT_CONFIRM = 4,
        FAIL = 5,
    }

    public partial class PlayerExploreGameContextState
    {
        public Dictionary<string, int> abilities;
        public string groupId;
        public string groupCode;
        public GameState state;
        public List<string> targets;
        public string stageId;
        public string nextStageId;
        public int stageNodeIndex;
        public string blockStageId;
        public List<string> broadCast;
        public long startTs;

        [Rva(0x52acc0)] public PlayerExploreGameContextState() { }
    }

    public partial class PlayerExploreGameContextNode
    {
        public DecisionNodeType type;
        public PlayerExploreGameContextNodeEvent nodeEvent;

        [Rva(0x52acc0)] public PlayerExploreGameContextNode() { }
    }

    public partial class PlayerExploreGameContextNodeEvent
    {
        public List<string> events;
        public List<PlayerExploreGameContextNodeEventChoice> choices;

        [Rva(0x52acc0)] public PlayerExploreGameContextNodeEvent() { }
    }

    public partial class PlayerExploreGameContextNodeEventChoice
    {
        public string eventId;
        public string choiceId;
        public Dictionary<string, int> abilitiesDelta;
        public Dictionary<string, int> abilitiesCondition;
        public float successRate;

        [Rva(0x52acc0)] public PlayerExploreGameContextNodeEventChoice() { }
    }

    public partial class PlayerExploreGameContextMap
    {
        public PlayerExploreGameContextMapDisplay display;

        [Rva(0x52acc0)] public PlayerExploreGameContextMap() { }
    }

    public partial class PlayerExploreGameContextMapDisplay
    {
        public int nodeSeed;
        public int pathSeed;
        public List<PlayerExploreGameContextMapControlPoint> controlPoints;

        [Rva(0x52acc0)] public PlayerExploreGameContextMapDisplay() { }
    }

    public partial class PlayerExploreGameContextMapControlPoint
    {
        public string stageId;
        public PlayerPosition pos;

        [Rva(0x52acc0)] public PlayerExploreGameContextMapControlPoint() { }
    }

    public partial class PlayerPosition
    {
        public int x;
        public int y;

        [Rva(0x52acc0)] public PlayerPosition() { }
    }

    public partial class PlayerExploreGameContextLog
    {
        public List<string> passEvents;
        public List<string> passTargets;

        [Rva(0x52acc0)] public PlayerExploreGameContextLog() { }
    }

    public partial class PlayerExploreOuterContext
    {
        public bool isOpen;
        public Dictionary<string, PlayerExploreOuterContextMissionState> mission;
        public PlayerExploreGameResult lastGameResult;
        public List<PlayerExploreOuterContextHistoryPath> historyPaths;

        [Rva(0x52acc0)] public PlayerExploreOuterContext() { }
    }

    public partial class PlayerExploreGameResult
    {
        public string groupId;
        public string groupCode;
        public Dictionary<string, int> heritageAbilities;

        [Rva(0x52acc0)] public PlayerExploreGameResult() { }
    }

    public partial class PlayerExploreOuterContextMissionState
    {
        public int state;
        public List<int> progress;

        [Rva(0x52acc0)] public PlayerExploreOuterContextMissionState() { }
    }

    public partial class PlayerExploreOuterContextHistoryPath
    {
        public bool success;
        public PlayerExploreGameContextMapDisplay path;

        [Rva(0x52acc0)] public PlayerExploreOuterContextHistoryPath() { }
    }
}
