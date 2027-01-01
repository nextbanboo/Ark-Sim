using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharWordTable
{
    public Dictionary<string, CharWordData> charWords;
    public Dictionary<string, CharExtraWordData> charExtraWords;
    public Dictionary<string, VoiceLangData> voiceLangDict;
    public VoiceLangType defaultLangType;
    public List<string> newTagList;
    public Dictionary<VoiceLangType, VoiceLangTypeData> voiceLangTypeDict;
    public Dictionary<VoiceLangGroupType, VoiceLangGroupData> voiceLangGroupTypeDict;
    public Dictionary<string, VoiceLangType> charDefaultTypeDict;
    public Dictionary<VoiceLangType, List<NewVoiceTimeData>> startTimeWithTypeDict;
    public List<VoiceLangGroupType> displayGroupTypeList;
    public List<VoiceLangType> displayTypeList;
    public CharWordShowType playVoiceRange;
    public Dictionary<string, FestivalVoiceData> fesVoiceData;
    public Dictionary<string, FestivalVoiceWeightData> fesVoiceWeight;
    public Dictionary<string, ExtraVoiceConfigData> extraVoiceConfigData;

    [Rva(0x24669e0)] public bool ShouldSerializenewTagList() { throw new NoImpl(0x24669e0); }
    [Rva(0x2466a20)] public bool ShouldSerializestartTimeWithTypeDict() { throw new NoImpl(0x2466a20); }
    [Rva(0x2466960)] public bool ShouldSerializedisplayGroupTypeList() { throw new NoImpl(0x2466960); }
    [Rva(0x24669a0)] public bool ShouldSerializedisplayTypeList() { throw new NoImpl(0x24669a0); }
    [Rva(0x2466a60)] public CharWordTable() { throw new NoImpl(0x2466a60); }
}
