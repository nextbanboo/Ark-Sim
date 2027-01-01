using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerFirework
{
    public bool unlock;
    public PlayerPlate plate;
    public PlayerAnimal animal;

    [Rva(0x225a600)] public PlayerFirework() { throw new NoImpl(0x225a600); }

    public partial class PlayerPlate
    {
        public Dictionary<string, int> unlock;
        public List<FireworkData.PlateSlotData> slots;

        [Rva(0x225ca40)] public PlayerPlate() { throw new NoImpl(0x225ca40); }
    }

    public partial class PlayerAnimal
    {
        public Dictionary<string, int> unlock;
        public string select;

        [Rva(0x2250cb0)] public PlayerAnimal() { throw new NoImpl(0x2250cb0); }
    }
}
