using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ItemBundle : ISharedItemModel
{
    public string id;
    public int count;
    public ItemType type;

    public bool isEmpty
    {
        [Rva(0x246eb00)] get { throw new NoImpl(0x246eb00); }
    }
    [Rva(0x246eaa0)] public ItemBundle(string itemId, ItemType itemType, int count) { throw new NoImpl(0x246eaa0); }
    [Rva(0x52acc0)] public ItemBundle() { }
    [Rva(0x246ea60)] public void _Init(string itemId_, ItemType itemType_, int count_) { throw new NoImpl(0x246ea60); }
    [Rva(0x246e9a0)] public override int GetHashCode() { throw new NoImpl(0x246e9a0); }
    [Rva(0x246ea10)] public bool IsSameItem(ItemBundle other) { throw new NoImpl(0x246ea10); }
    [Rva(0x246e870)] public override bool Equals(object obj) { throw new NoImpl(0x246e870); }
    [Rva(0x52cd50)] public ItemType GetItemType() { return type; }
    [Rva(0x52e660)] public string GetItemId() { return id; }
    [Rva(0x52cd30)] public int GetItemCount() { return count; }
    [Rva(0x52ce50)] public void SetItemCount(int count_) { throw new NoImpl(0x52ce50); }
}
