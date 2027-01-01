using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharmItemData
{
    public string id;
    public int sort;
    public string name;
    public string icon;
    public string itemUsage;
    public string itemDesc;
    public string itemObtainApproach;
    public CharmRarity rarity;
    public string desc;
    public int price;
    public string specialObtainApproach;
    public string charmType;
    public bool obtainInRandom;
    public string[] dropStages;
    public RuneTable.PackedRuneData runeData;

    public string charmEffect
    {
        [Rva(0x2467540)] get { throw new NoImpl(0x2467540); }
    }
    [Rva(0x52acc0)] public CharmItemData() { }
}
