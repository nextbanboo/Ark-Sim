using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct CharQuery
{
    public static CharQuery EMPTY;
    public string charId;
    public bool isToken;
    public string tmplId;

    [Rva(0x60ec20)] public bool IsEmpty() { throw new NoImpl(0x60ec20); }
    [Rva(0x2684a10)] public static CharQuery SimpleChar(string charId) { return new CharQuery { charId = charId }; }
    [Rva(0x2684a40)] public static CharQuery TemplateChar(string charId, string tmplId) { throw new NoImpl(0x2684a40); }
    [Rva(0x26846a0)] public static CharQuery FromPlayer(PlayerCharacter playerChar) { throw new NoImpl(0x26846a0); }
    [Rva(0x2684760)] public static CharQuery FromSharedChar(SharedCharData sharedData) { throw new NoImpl(0x2684760); }
    [Rva(0x2684950)] public static CharQuery FromSkin(CharSkinData skinData) { throw new NoImpl(0x2684950); }
    [Rva(0x2684820)] public static CharQuery FromSkinId(string skinId) { throw new NoImpl(0x2684820); }
    [Rva(0x2684a80)] public override string ToString() { throw new NoImpl(0x2684a80); }
    static CharQuery() { } // .cctor 0x527f60: static data is imported from original memory
}
