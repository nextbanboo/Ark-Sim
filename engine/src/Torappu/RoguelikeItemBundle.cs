using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RoguelikeItemBundle : ISharedItemModel
{
    public int sub;
    public string id;
    public int count;

    [Rva(0x2476d20)] public ItemType GetItemType() { return ItemType.ROGUELIKE; }
    [Rva(0x523c50)] public string GetItemId() { return id; }
    [Rva(0x52cd60)] public int GetItemCount() { return count; }
    [Rva(0x52d080)] public void SetItemCount(int count) { throw new NoImpl(0x52d080); }
    [Rva(0x52acc0)] public RoguelikeItemBundle() { }
}
