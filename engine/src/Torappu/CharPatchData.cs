using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharPatchData
{
    public Dictionary<string, PatchInfo> infos;
    public Dictionary<string, CharacterData> patchChars;
    public Dictionary<string, UnlockCond> unlockConds;
    public Dictionary<string, PatchDetailInfo> patchDetailInfoList;

    [Rva(0x2466530)] public CharPatchData() { throw new NoImpl(0x2466530); }

    public partial class PatchInfo
    {
        public List<string> tmplIds;
        public string defaultPatch;

        [Rva(0x24725d0)] public PatchInfo() { throw new NoImpl(0x24725d0); }
    }

    public partial class UnlockCond
    {
        public List<Item> conds;

        [Rva(0x247ce30)] public UnlockCond() { throw new NoImpl(0x247ce30); }

        public partial class Item
        {
            public string stageId;
            public PlayerBattleRank completeState;
            public long unlockTs;

            [Rva(0xd7d840)] public bool ShouldSerializeunlockTs() { return unlockTs != 0; }
            [Rva(0x52acc0)] public Item() { }
        }
    }

    public partial class PatchDetailInfo
    {
        public string patchId;
        public int sortId;
        public string infoParam;
        public int transSortId;

        [Rva(0x52acc0)] public PatchDetailInfo() { }
    }
}
