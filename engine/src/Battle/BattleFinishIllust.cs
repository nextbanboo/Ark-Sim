using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct BattleFinishIllust
{
    public static BattleFinishIllust EMPTY;
    public int instId;
    public CharUISkinStruct overrideSkin;
    public CharWordData overrideCharWord;

    [Rva(0x60ec30)] public CharUISkinStruct GetValidSkin() { throw new NoImpl(0x60ec30); }
    static BattleFinishIllust() { } // .cctor 0x60ecf0: static data is imported from original memory
}
