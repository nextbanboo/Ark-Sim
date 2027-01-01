using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class MusicSingleData
    {
        public string bgmId;
        public int bgmSortId;
        public long bgmStartTime;
        public string bgmName;
        public string gameMusicId;
        public string obtainApproach;
        public string bgmDescUnlocked;
        public string unlockType;
        public List<string> unlockParams;

        [Rva(0x52acc0)] public MusicSingleData() { }
    }
}
