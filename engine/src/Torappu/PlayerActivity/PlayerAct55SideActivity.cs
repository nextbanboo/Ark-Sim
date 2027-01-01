using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct55SideActivity
    {
        public int coin;
        public List<string> favorList;
        public bool outerOpen;
        public Dictionary<string, News> newspaperMap;
        public int totalHighScore;

        [Rva(0x224ef20)] public PlayerAct55SideActivity() { throw new NoImpl(0x224ef20); }

        public partial class News
        {
            public int highScore;
            public int state;
            public List<string> cardList;

            [Rva(0x52acc0)] public News() { }
        }
    }
}
