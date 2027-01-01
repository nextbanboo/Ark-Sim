using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu;

// Nested class added in the second skeleton revision

partial class CharacterData
{
    partial class TalentDataBundle
    {
        public sealed partial class __c
        {
            public static __c __9;
            public static Comparison<TalentData> __9__2_0;
            public static Comparison<TalentData> __9__3_0;
            public static Comparison<TalentData> __9__4_0;

            static __c() { } // .cctor 0x247cd30: static data is imported from original memory
            [Rva(0x52acc0)] public __c() { }
            [Rva(0x247c770)] public int _DoGetTalent_b__2_0(TalentData lhs, TalentData rhs) { throw new NoImpl(0x247c770); }
            [Rva(0x247c9e0)] public int _TryGetInitTalent_b__3_0(TalentData lhs, TalentData rhs) { throw new NoImpl(0x247c9e0); }
            [Rva(0x247ca30)] public int _TryGetNextTalent_b__4_0(TalentData lhs, TalentData rhs) { throw new NoImpl(0x247ca30); }
        }
    }
}

partial class CharacterData
{
    public partial class MasterData
    {
        public int level;
        public string masterId;
        public TalentData talentData;

        [Rva(0x52acc0)] public MasterData() { }
    }

    public partial class MasterDataBundle
    {
        public MasterData[] candidates;

        [Rva(0x2470350)] public bool TryGetMaster(MasterInfo masterInfo, out TalentData data) { throw new NoImpl(0x2470350); }
        [Rva(0x52acc0)] public MasterDataBundle() { }
    }
}
