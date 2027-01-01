using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RuneTable
{
    public List<RuneStageExtraData> runeStages;

    [Rva(0x52acc0)] public RuneTable() { }

    public partial class PackedRuneData
    {
        public string id;
        public float points;
        public string mutexGroupKey;
        public string description;
        public List<RuneData> runes;

        [Rva(0x25677e0)] public PackedRuneData Duplicate() { throw new NoImpl(0x25677e0); }
        [Rva(0x52acc0)] public PackedRuneData() { }
    }

    public partial class RuneStageExtraData
    {
        public string stageId;
        public List<PackedRuneData> runes;

        [Rva(0x52acc0)] public RuneStageExtraData() { }
    }
}
