using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RoguelikeGameCharBuffBattleData
{
    public string charBuffId;
    public List<uint> charUniqueIds;
    public List<RoguelikeBuff> buffs;

    [Rva(0x52acc0)] public RoguelikeGameCharBuffBattleData() { }
}
