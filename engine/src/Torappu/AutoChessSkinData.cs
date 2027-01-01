using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AutoChessSkinData
{
    public string id;
    public string name;
    public AutoChessSkinType type;
    public string skinTrapId;
    public ItemRarity rarity;
    public int sortId;
    public bool isTimeLimit;
    public string thumbnailPicId;
    public string previewPicId;
    public string backgroundPreviewPicId;
    public AutoChessSkinVoicePackType voicePackType;
    public string voiceCv;
    public long skinStartTime;
    public string skinDesc;
    public string usageDesc;
    public string skinApproach;
    public Dictionary<string, AutoChessSkinTimeLimitInfo> timeLimitInfoList;

    [Rva(0x2377410)] public AutoChessSkinData() { throw new NoImpl(0x2377410); }
}
