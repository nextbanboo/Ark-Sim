using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PersistentSingleton<T> : SingletonMonoBehaviour<T> where T : MonoBehaviour
{
    public void DestroyMe(bool immediately) { throw new NoImpl(0x0); }
    public override void OnInit() { throw new NoImpl(0x0); }
    public override void OnDuplicated() { throw new NoImpl(0x0); }
    public PersistentSingleton() { throw new NoImpl(0x0); }
}
