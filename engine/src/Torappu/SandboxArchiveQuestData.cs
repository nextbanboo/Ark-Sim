using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxArchiveQuestData : IComparable<SandboxArchiveQuestData>
{
    public const string FORMAT_AVG_ID = "avg_{0}";
    public const string FORMAT_CG_ID = "cg_{0}_{1}";
    public string id;
    public int sortId;
    public SandboxArchiveQuestType questType;
    public string name;
    public string desc;
    public List<SandboxArchiveQuestAvgData> avgDataList;
    public List<SandboxArchiveQuestCgData> cgDataList;
    public List<string> npcPicIdList;
    public SandboxArchiveQuestZoneData zoneData;

    [Rva(0x2574970)] public int CompareTo(SandboxArchiveQuestData other) { throw new NoImpl(0x2574970); }
    [Rva(0x25749c0)] public string GetAvgFuncId() { throw new NoImpl(0x25749c0); }
    [Rva(0x2574a00)] public string GetCgFuncId(string cgId) { throw new NoImpl(0x2574a00); }
    [Rva(0x52acc0)] public SandboxArchiveQuestData() { }
}
