using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct CharUISkinStruct
{
    public static CharUISkinStruct EMPTY;
    public string charId;
    public string skinId;
    public bool showSpDynIllust;

    public bool isEmpty
    {
        [Rva(0x1b6e7a0)] get { throw new NoImpl(0x1b6e7a0); }
    }
    [Rva(0x2685dd0)] public CharUISkinStruct(CharSkinData data, bool showSpDynIllust) : this() { throw new NoImpl(0x2685dd0); }
    [Rva(0x2685b30)] public CharUISkinStruct(string charId, string skinId, bool showSpDynIllust) : this() { throw new NoImpl(0x2685b30); }
    [Rva(0x2685d50)] public CharUISkinStruct(string charId, string skinId) : this() { throw new NoImpl(0x2685d50); }
    [Rva(0x2685a60)] public CharUISkinStruct(CharSkinData data) : this() { throw new NoImpl(0x2685a60); }
    [Rva(0x2685bd0)] public CharUISkinStruct(string skinId, bool showSpDynIllust) : this() { throw new NoImpl(0x2685bd0); }
    [Rva(0x2685520)] public string GetIllustId() { throw new NoImpl(0x2685520); }
    [Rva(0x2685120)] public string GetDynIllustId() { throw new NoImpl(0x2685120); }
    [Rva(0x26857f0)] public bool HasSpDynIllust() { throw new NoImpl(0x26857f0); }
    [Rva(0x2685280)] public string GetDynPortraitId() { throw new NoImpl(0x2685280); }
    [Rva(0x2684f40)] public string GetDynEntranceId() { throw new NoImpl(0x2684f40); }
    [Rva(0x26853c0)] public string GetIllustIdForBattle() { throw new NoImpl(0x26853c0); }
    [Rva(0x2684ae0)] public string GetAvatarId() { throw new NoImpl(0x2684ae0); }
    [Rva(0x2685680)] public string GetPortraitId() { throw new NoImpl(0x2685680); }
    [Rva(0x2684c50)] public string GetBuildingId() { throw new NoImpl(0x2684c50); }
    [Rva(0x2685920)] public bool VerifyMe(PlayerCharacter playerChar) { throw new NoImpl(0x2685920); }
    [Rva(0x1ee4df0)] public bool Equals(CharUISkinStruct other) { throw new NoImpl(0x1ee4df0); }
    [Rva(0x2684da0)] public CharQuery GetCharQuery() { throw new NoImpl(0x2684da0); }
    [Rva(0x26859b0)] public bool _TryGetAndCheckSkinData(out CharSkinData skinData) { throw new NoImpl(0x26859b0); }
    static CharUISkinStruct() { } // .cctor 0x527f60: static data is imported from original memory
}
