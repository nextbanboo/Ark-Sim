using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattlePlayerData
{
    public PlayerSide playerSide;
    public BattleCharacterData[] characters;
    public BattleCharacterData[] tokens;

    [Rva(0xb5a300)] public void Append(BattlePlayerData other) { throw new NoImpl(0xb5a300); }
    [Rva(0xb5a4b0)] public bool ContainCharacters(string id) { throw new NoImpl(0xb5a4b0); }
    [Rva(0xb5a530)] public bool ContainTokens(string id) { throw new NoImpl(0xb5a530); }
    [Rva(0xb5a5b0)] public BattlePlayerData Duplicate() { throw new NoImpl(0xb5a5b0); }
    [Rva(0xb5a800)] public BattlePlayerData() { throw new NoImpl(0xb5a800); }
}
