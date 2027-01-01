using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookAvgData
{
    public string storyId;
    public string storySetId;
    public int storySort;
    public bool storyCanShow;
    public string storyIntro;
    public string storyInfo;
    public string storyTxt;

    [Rva(0x52acc0)] public HandbookAvgData() { }
}
