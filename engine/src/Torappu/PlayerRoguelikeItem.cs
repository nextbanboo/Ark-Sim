using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeItem
{
    public string instId;
    public string id;
    public int count;
    public long ts;
    public List<RoguelikeRecruitUpgradeCharacter> recruit;
    public List<RoguelikeRecruitUpgradeCharacter> upgrade;

    [Rva(0x225d550)] public PlayerRoguelikeItem() { throw new NoImpl(0x225d550); }
}
