using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EquipTalentData : TalentData
{
    public bool displayRangeId;
    public string upgradeDescription;
    public int talentIndex;
    public int[] validModeIndices;

    public override bool displayRange
    {
        [Rva(0x269d370)] get { throw new NoImpl(0x269d370); }
    }
    [Rva(0x269d160)] public override string GetDescription() { throw new NoImpl(0x269d160); }
    [Rva(0x269d2d0)] public EquipTalentData() { throw new NoImpl(0x269d2d0); }
}
