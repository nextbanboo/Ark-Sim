using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCrisisSocialInfo
{
    public int assistCnt;
    public int maxPnt;
    public List<AssistChar> chars;

    [Rva(0x2254440)] public PlayerCrisisSocialInfo() { throw new NoImpl(0x2254440); }

    public partial class AssistChar
    {
        public string charId;
        public int cnt;

        [Rva(0x52acc0)] public AssistChar() { }
    }
}
