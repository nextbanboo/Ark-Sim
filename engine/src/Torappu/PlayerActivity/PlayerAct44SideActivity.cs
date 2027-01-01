using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct44SideActivity
    {
        public int coin;
        public List<string> favorList;
        public int campaignCnt;
        public int informantPt;
        public Milestone milestone;
        public int businessDay;
        public Dictionary<string, int> unlockedCustomers;
        public Dictionary<string, int> unlockedTags;
        public bool isNew;
        public bool outerOpen;
        public PlayerInformant informant;

        [Rva(0x224eb40)] public PlayerAct44SideActivity() { throw new NoImpl(0x224eb40); }

        public partial class Milestone
        {
            public int point;
            public List<string> got;

            [Rva(0x52acc0)] public Milestone() { }
        }

        public enum InformantState
        {
            ENTRY = 0,
            CHOICE = 1,
            CHOICE_END = 2,
            BEFORE_SINGLE_RESULT = 3,
            SINGLE_RESULT = 4,
            RESULT = 5,
        }

        public partial class PlayerInformantInsight
        {
            public int patienceRecommend;
            public int trustRecommend;
            public int attentionRecommend;
            public int patienceMax;
            public int trustMax;
            public int attentionMax;

            [Rva(0x52acc0)] public PlayerInformantInsight() { }
        }

        public partial class PlayerInformantTrader
        {
            public int patience;
            public int trust;
            public int attention;
            public List<string> choices;
            public string lastChoice;

            [Rva(0x52acc0)] public PlayerInformantTrader() { }
        }

        public partial class PlayerInformantSettle
        {
            public string customerId;
            public string tagId;
            public bool success;
            public float successRate;
            public float incomeRate;
            public int income;

            [Rva(0x52acc0)] public PlayerInformantSettle() { }
        }

        public partial class PlayerInformant
        {
            public InformantState state;
            public List<int> customerList;
            public int curCustomer;
            public string newsId;
            public string customerId;
            public int round;
            public int basicIncome;
            public string tag;
            public string customerDialog;
            public string keeperDialog;
            public int insightTimes;
            public bool boom;
            public PlayerInformantInsight insight;
            public PlayerInformantTrader tradeInfo;
            public List<PlayerInformantSettle> settle;

            [Rva(0x52acc0)] public PlayerInformant() { }
        }
    }
}
