using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class UniEquipData
{
    public string uniEquipId;
    public string uniEquipName;
    public string uniEquipIcon;
    public string uniEquipDesc;
    public string typeIcon;
    public string typeName1;
    public string typeName2;
    public string equipShiningColor;
    public EvolvePhase showEvolvePhase;
    public EvolvePhase unlockEvolvePhase;
    public string charId;
    public string tmplId;
    public int showLevel;
    public int unlockLevel;
    public List<string> missionList;
    public Dictionary<string, int> unlockFavors;
    public Dictionary<int, List<ItemBundle>> itemCost;
    public UniEquipType type;
    public long uniEquipGetTime;
    public long uniEquipShowEnd;
    public int charEquipOrder;
    public bool hasUnlockMission;
    public bool isSpecialEquip;
    public string specialEquipDesc;
    public string specialEquipColor;
    public string charColor;

    [Rva(0x26a3f90)] public virtual bool ShouldSerializespecialEquipDesc() { return isSpecialEquip; }
    [Rva(0x26a3f90)] public virtual bool ShouldSerializespecialEquipColor() { return isSpecialEquip; }
    [Rva(0x52acc0)] public UniEquipData() { }
}
