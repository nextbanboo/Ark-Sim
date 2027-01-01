using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BattleUniEquipData
{
    public string resKey;
    public UniEquipTarget target;
    public bool isToken;
    public string validInGameTag;
    public string validInMapTag;
    public CharacterData.EquipTalentDataBundle addOrOverrideTalentDataBundle;
    public CharacterData.EquipTraitDataBundle overrideTraitDataBundle;

    [Rva(0x2464460)] public BattleUniEquipData() { throw new NoImpl(0x2464460); }
}
