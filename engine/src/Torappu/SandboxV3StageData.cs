using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3StageData
{
    public string stageId;
    public string code;
    public string name;
    public string description;
    public int maxDay;
    public float maxPlayTime;
    public float jumpTime;
    public int targetPowerValue;
    public List<int> dayTargetValues;
    public string[] taskPool;
    public int questPoolByDifficulty;
    public string statParams;
    public ListDict<string, SandboxV3PowerMilestoneData> milestones;
    public List<string> taskSlots;
    public List<SandboxV3StageInitialItemData> initialItemData;
    public int squadMax;
    public int initialRecruitNum;
    public int dayPassRecruitNum;
    public string levelRune;
    public string firstDayDescription;
    public string levelBgm;
    public bool isFormationSaved;

    [Rva(0x237c7a0)] public bool ShouldSerializesquadMax() { throw new NoImpl(0x237c7a0); }
    [Rva(0x2579c70)] public bool ShouldSerializeinitialRecruitNum() { throw new NoImpl(0x2579c70); }
    [Rva(0x22224a0)] public bool ShouldSerializedayPassRecruitNum() { throw new NoImpl(0x22224a0); }
    [Rva(0x2579c80)] public SandboxV3StageData() { throw new NoImpl(0x2579c80); }
}
