using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class MusicData
    {
        public string defaultMusic;
        public Dictionary<string, MusicSingleData> musicDatas;

        [Rva(0x24712a0)] public MusicData() { throw new NoImpl(0x24712a0); }
    }
}
