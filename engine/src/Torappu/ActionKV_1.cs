using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActionKV<TKey>
{
    public TKey key;
    public ActionArray value;

    public ActionKV() {  }
    public ActionKV(TKey key, ActionArray value) { throw new NoImpl(0x0); }
    public override string ToString() { throw new NoImpl(0x0); }
    public static implicit operator KeyValuePair<TKey, ActionArray>(ActionKV<TKey> kv) { throw new NoImpl(0x0); }
    public static implicit operator ActionKV<TKey>(KeyValuePair<TKey, ActionArray> kv) { throw new NoImpl(0x0); }
}
