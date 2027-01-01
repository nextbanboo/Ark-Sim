using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookInfoData
{
    public string charID;
    public string infoName;
    public bool isLimited;
    public HandBookStoryViewData[] storyTextAudio;
    public List<HandbookAvgGroupData> handbookAvgList;

    [Rva(0x533db0)] public bool ShouldSerializeisLimited() { return isLimited; }
    [Rva(0x246e080)] public HandbookInfoData() { throw new NoImpl(0x246e080); }
}
