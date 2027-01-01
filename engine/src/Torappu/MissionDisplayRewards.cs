using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct MissionDisplayRewards : ISharedItemModel
{
    public ItemType type;
    public string id;
    public int count;

    [Rva(0x2470e80)] public MissionDisplayRewards(ItemType type_, string id_, int count_) : this() { throw new NoImpl(0x2470e80); }
    [Rva(0x875bb0)] public ItemType GetItemType() { return type; }
    [Rva(0x875ba0)] public string GetItemId() { throw new NoImpl(0x875ba0); }
    [Rva(0x5223a0)] public int GetItemCount() { throw new NoImpl(0x5223a0); }
    [Rva(0x52d0a0)] public void SetItemCount(int count_) { throw new NoImpl(0x52d0a0); }
}
