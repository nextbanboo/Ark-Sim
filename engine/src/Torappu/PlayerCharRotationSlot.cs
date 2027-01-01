using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCharRotationSlot
{
    public string charId;
    public string skinId;
    public bool skinSp;

    [Rva(0x215a360)] public CharUISkinStruct GetSkinStruct() { throw new NoImpl(0x215a360); }
    [Rva(0x52acc0)] public PlayerCharRotationSlot() { }
}
