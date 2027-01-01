using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core;

public partial class TweenLink
{
    public GameObject target;
    public LinkBehaviour behaviour;
    public bool lastSeenActive;

    [Rva(0x4525c40)] public TweenLink(GameObject target, LinkBehaviour behaviour) { throw new NoImpl(0x4525c40); }
    protected TweenLink() { } // Placeholder: for subclasses and for loading snapshots
}
