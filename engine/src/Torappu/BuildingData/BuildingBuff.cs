using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class BuildingBuff
    {
        public string buffId;
        public string buffName;
        public string buffIcon;
        public string skillIcon;
        public int sortId;
        public string buffColor;
        public string textColor;
        public BuffCategory buffCategory;
        public RoomType roomType;
        public string description;
        public int efficiency;
        public int targetGroupSortId;
        public HashSet<string> targets;

        [Rva(0x24649f0)] public BuildingBuff() { throw new NoImpl(0x24649f0); }
    }
}
