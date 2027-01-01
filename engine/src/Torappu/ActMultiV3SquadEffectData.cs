using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3SquadEffectData
{
    public string id;
    public string iconId;
    public int sortId;
    public string name;
    public string themeColor;
    public string buffDesc;
    public string debuffDesc;
    public Token token;
    public RuneTable.PackedRuneData runeData;
    public bool isInitial;

    [Rva(0x52acc0)] public ActMultiV3SquadEffectData() { }

    public partial class Token
    {
        public string name;
        public string desc;
        public string iconId;

        [Rva(0x52acc0)] public Token() { }
    }
}
