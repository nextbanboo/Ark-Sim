using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2ItemTrapData
{
    public string itemId;
    public string trapId;
    public int trapPhase;
    public int trapLevel;
    public int skillIndex;
    public int skillLevel;
    public int buildingLevel;
    public string updatedItemId;
    public string minLevelItemId;
    public string baseItemName;
    public SandboxV2TrapItemType itemType;
    public SandboxV2ItemTrapTag itemTag;
    public string buffId;

    [Rva(0x2380940)] public bool ShouldSerializebuffId() { throw new NoImpl(0x2380940); }
    [Rva(0x52acc0)] public SandboxV2ItemTrapData() { }
}
