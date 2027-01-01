using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.HalfIdle;

public partial class HalfIdleInput
{
    public ListDict<string, List<string>> trapPoolDict;
    public List<string> plotIdList;
    public List<BattleCharacterData> exBattleTraps;

    [Rva(0xbbda10)] public HalfIdleInput() { throw new NoImpl(0xbbda10); }
}
