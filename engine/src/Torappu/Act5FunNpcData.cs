using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act5FunNpcData
{
    public string npcId;
    public string avatarId;
    public string name;
    public float priority;
    public NpcStrategy specialStrategy;
    public float npcProb;
    public float defaultEnemyScore;

    [Rva(0x52acc0)] public Act5FunNpcData() { }
}
