using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CartComponents
{
    public string compId;
    public int sortId;
    public CartAccessoryType type;
    public List<CartAccessoryPos> posList;
    public ListDict<CartAccessoryPos, List<string>> posIdDict;
    public string name;
    public string icon;
    public int showScores;
    public string itemUsage;
    public string itemDesc;
    public string itemObtain;
    public int rarity;
    public string detailDesc;
    public int price;
    public string specialObtain;
    public bool obtainInRandom;
    public string additiveColor;

    [Rva(0x52acc0)] public CartComponents() { }

    public enum CartAccessoryType
    {
        NONE = 0,
        ROOF = 1,
        HEADSTOCK = 2,
        TRUNK = 3,
        CAR_OS = 4,
    }

    public enum CartAccessoryPos
    {
        NONE = 0,
        ROOF = 1,
        HEADSTOCK = 2,
        TRUNK_01 = 3,
        TRUNK_02 = 4,
        CAR_OS_01 = 5,
        CAR_OS_02 = 6,
    }
}
