using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct29SideActivity
    {
        public int actCoin;
        public int accessToken;
        public List<string> favorList;
        public bool rareMelodyMade;
        public MajorNpcInfo majorNPC;
        public HiddenNpcInfo hiddenNPC;
        public DailyNpcInfo dailyNPC;
        public Dictionary<string, int> fragmentBag;
        public Dictionary<string, int> melodyBag;
        public Dictionary<string, int> melodyNax;
        public Dictionary<string, int> majorFinDic;

        [Rva(0x224e130)] public PlayerAct29SideActivity() { throw new NoImpl(0x224e130); }

        public partial class NpcInfo
        {
            public string npc;
            public int tryTimes;
            public bool hasRecv;

            [Rva(0x52acc0)] public NpcInfo() { }
        }

        public partial class MajorNpcInfo
        {
            public bool isOpen;
            public NpcInfo npc;

            [Rva(0x52acc0)] public MajorNpcInfo() { }
        }

        public partial class HiddenNpcInfo
        {
            public bool needShow;
            public NpcInfo npc;

            [Rva(0x52acc0)] public HiddenNpcInfo() { }
        }

        public partial class DailyNpcInfo
        {
            public Dictionary<string, NpcInfo> slot;

            [Rva(0x2248d50)] public DailyNpcInfo() { throw new NoImpl(0x2248d50); }
        }
    }
}
