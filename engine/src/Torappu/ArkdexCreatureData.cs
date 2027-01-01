using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexCreatureData
{
    public int creatureNumId;
    public string enemyId;
    public string deployedEnemyId;
    public string trapId;
    public float uiDisplayScale;
    public float followScale;
    public float animSpeedFollow;
    public int rarity;
    public bool specialRarity;
    public int sortId;
    public string orderId;
    public string name;
    public string creatureIcon;
    public string worldEntityId;
    public int alterNumId;
    public bool upWeightTagIsShow;
    public string advantageType;
    public string description;
    public List<string> abilities;
    public string obtainApproach;
    public float hp;
    public float atk;
    public float def;
    public float mag;
    public float moveSpeed;
    public float atkSpeed;
    public int hpPct;
    public int atkPct;
    public int defPct;
    public int magPct;
    public int moveSpeedPct;
    public int atkSpeedPct;

    [Rva(0x2373110)] public bool ShouldSerializealterNumId() { throw new NoImpl(0x2373110); }
    [Rva(0x18b7330)] public bool ShouldSerializeupWeightTagIsShow() { return upWeightTagIsShow; }
    [Rva(0x2373120)] public ArkdexCreatureData() { throw new NoImpl(0x2373120); }
}
