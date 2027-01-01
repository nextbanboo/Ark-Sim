using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookTeamDB : Torappu.DB.SimpleKVTable<HandbookTeamData, HandbookTeamDB>
{
    public const string DEFAULT_POWER_ID = "none";
    public const string RHODES_ID = "rhodes";

    [Rva(0x205f1d0)] public bool TryGetTeamSort(string powerId, out int teamSort) { throw new NoImpl(0x205f1d0); }
    [Rva(0x205f110)] public bool IsTeamIconRaw(string powerId) { throw new NoImpl(0x205f110); }
    [Rva(0x205f030)] public static Color GetColor(string colorString) { throw new NoImpl(0x205f030); }
    [Rva(0x205f2b0)] public HandbookTeamDB() { throw new NoImpl(0x205f2b0); }

    public enum PowerLevel
    {
        Nation = 0,
        Group = 1,
        Team = 2,
    }
}
