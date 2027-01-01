using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class BuildingCharacter
    {
        public string charId;
        public long maxManpower;
        public List<BuildingBuffCharSlot> buffChar;

        [Rva(0x52acc0)] public BuildingCharacter() { }
    }
}
