using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct27SideActivity
    {
        public int day;
        public bool signedIn;
        public Dictionary<string, int> stock;
        public ItemBundle reward;
        public SaleState state;
        public Sale sale;
        public MilestoneInfo milestone;
        public List<string> favorList;
        public int coin;
        public int campaignCnt;

        [Rva(0x224ddd0)] public PlayerAct27SideActivity() { throw new NoImpl(0x224ddd0); }

        public enum SaleState
        {
            BEFORE_SALE = 0,
            PURCHASE = 1,
            SELL = 2,
            BEFORE_SETTLE = 3,
            AFTER_SETTLE = 4,
        }

        public enum SellGoodState
        {
            NONE = 0,
            DRINK = 1,
            FOOD = 2,
            SOUVENIR = 3,
        }

        public partial class InquireInfo
        {
            public int cur;
            public int max;

            [Rva(0x52acc0)] public InquireInfo() { }
        }

        public partial class PrePurchaseInfo
        {
            public int strategy;
            public Dictionary<string, int[]> shops;

            [Rva(0x22610a0)] public PrePurchaseInfo() { throw new NoImpl(0x22610a0); }
        }

        public partial class PurchaseInfo
        {
            public int strategy;
            public int count;

            [Rva(0x52acc0)] public PurchaseInfo() { }
        }

        public partial class PreSellInfo
        {
            public int price;
            public Dictionary<string, int[]> shops;

            [Rva(0x2261130)] public PreSellInfo() { throw new NoImpl(0x2261130); }
        }

        public partial class SellInfo
        {
            public int price;
            public int count;
            public int bonus;

            [Rva(0x52acc0)] public SellInfo() { }
        }

        public partial class Sale
        {
            public SellGoodState stateSell;
            public InquireInfo inquire;
            public string groupId;
            public Dictionary<string, int> buyers;
            public Dictionary<string, PrePurchaseInfo[]> purchasesTmp;
            public Dictionary<string, Dictionary<string, PurchaseInfo>> purchases;
            public Dictionary<string, PreSellInfo[]> sellsTmp;
            public Dictionary<string, Dictionary<string, SellInfo>> sells;

            [Rva(0x22624c0)] public Sale() { throw new NoImpl(0x22624c0); }
        }

        public partial class MilestoneInfo
        {
            public int point;
            public List<string> got;

            [Rva(0x224ac70)] public MilestoneInfo() { throw new NoImpl(0x224ac70); }
        }
    }
}
