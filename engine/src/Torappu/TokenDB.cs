using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TokenDB : Torappu.DB.SimpleKVTable<CharacterData, TokenDB>
{
    [Rva(0x215ecd0)] public bool TryGetName(string key, out string name) { throw new NoImpl(0x215ecd0); }
    [Rva(0x215edd0)] public TokenDB() { throw new NoImpl(0x215edd0); }
}
