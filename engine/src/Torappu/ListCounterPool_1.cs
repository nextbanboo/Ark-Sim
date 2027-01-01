using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ListCounterPool<TItem> : List<KeyValuePair<TItem, int>> where TItem : IEquatable<TItem>
{
    public ListCounterPool() { throw new NoImpl(0x0); }
    public ListCounterPool(int capacity) { throw new NoImpl(0x0); }
    public void Clear(TItem item) { throw new NoImpl(0x0); }
    public bool ContainsKey(TItem item) { throw new NoImpl(0x0); }
    public void Push(TItem item) { for(int i=0;i<Count;i++){var p=this[i];if(p.Key.Equals(item)){this[i]=new KeyValuePair<TItem,int>(p.Key,unchecked(p.Value+1));return;}} Add(new KeyValuePair<TItem,int>(item,1)); }
    public bool Pop(TItem item) { throw new NoImpl(0x0); }
    public int GetCount(TItem item) { throw new NoImpl(0x0); }
    public int _IndexOf(TItem item) { throw new NoImpl(0x0); }
}
