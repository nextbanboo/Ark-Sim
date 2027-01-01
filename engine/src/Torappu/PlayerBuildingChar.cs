using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingChar
{
    public string charId;
    public DateTime lastApAddTime;
    public long ap;
    public string roomSlotId;
    public int index;
    public int changeScale;
    public BubbleContainer bubble;
    public string skinIdInVisit;

    [Rva(0x2251440)] public PlayerBuildingChar() { throw new NoImpl(0x2251440); }

    public partial class BubbleContainer
    {
        public PlayerBuildingCharBubble normal;
        public PlayerBuildingCharBubble assist;
        public PlayerBuildingCharBubble privateBubble;

        [Rva(0x2246c60)] public BubbleContainer() { throw new NoImpl(0x2246c60); }
    }
}
