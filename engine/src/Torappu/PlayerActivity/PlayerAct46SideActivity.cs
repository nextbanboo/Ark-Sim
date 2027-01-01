using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct46SideActivity
    {
        public int coin;
        public List<string> favorList;
        public bool outerOpen;
        public PlayerMonopolyGame game;
        public Dictionary<string, PlayerMonopolyStage> monoStages;

        [Rva(0x52acc0)] public PlayerAct46SideActivity() { }

        public partial class PlayerMonopolyGame
        {
            public string stageId;
            public long startTs;
            public List<PlayerMonopolyBuff> buff;
            public int turn;
            public List<int> cardList;
            public int lastCard;
            public int step;
            public List<PlayerMonopolyStageNode> nodeList;
            public PlayerMonopolyTaskPanelInfo task;

            [Rva(0x52acc0)] public PlayerMonopolyGame() { }
        }

        public partial class PlayerMonopolyTaskItemProcess
        {
            public string requireType;
            public int value;
            public int target;

            [Rva(0x52acc0)] public PlayerMonopolyTaskItemProcess() { }
        }

        public partial class PlayerMonopolyTask
        {
            public string id;
            public int point;
            public List<PlayerMonopolyTaskItemProcess> process;

            [Rva(0x52acc0)] public PlayerMonopolyTask() { }
        }

        public partial class PlayerMonopolyBuff
        {
            public string id;
            public BuffProcess process;

            [Rva(0x52acc0)] public PlayerMonopolyBuff() { }

            public partial class BuffProcess
            {
                public int value;
                public int target;

                [Rva(0x52acc0)] public BuffProcess() { }
            }
        }

        public enum MonopolyStageStatus
        {
            LOCK = 0,
            UNLOCK = 1,
            PASS = 2,
        }

        public partial class PlayerMonopolyStage
        {
            public MonopolyStageStatus state;
            public int highScore;

            [Rva(0x52acc0)] public PlayerMonopolyStage() { }
        }

        public partial class PlayerMonopolyStageNode
        {
            public string resourceId;
            public int resourceBasicCount;
            public int buffRate;
            public bool isNodeLock;
            public bool hasChest;

            [Rva(0x52acc0)] public PlayerMonopolyStageNode() { }
        }

        public partial class PlayerMonopolyTaskPanelInfo
        {
            public List<PlayerMonopolyTask> shortList;
            public List<PlayerMonopolyTask> longList;
            public int score;

            [Rva(0x52acc0)] public PlayerMonopolyTaskPanelInfo() { }
        }
    }
}
