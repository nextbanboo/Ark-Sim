using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class EmptyEffect : Effect
{
    public float _delayToFinish;
    public bool _allowAutoReuse;
    public int _preloadCnt;

    public override bool allowAutoReuse
    {
        [Rva(0x12c7780)] get { return _allowAutoReuse; }
    }
    public override int preloadCnt
    {
        [Rva(0x12c7960)] get { return _preloadCnt; }
    }
    public override SpawnLocation spawnLocation
    {
        [Rva(0x12c79c0)] get { return default; }
    }
    public override bool useBodyDirection
    {
        [Rva(0x12c7a20)] get { return default; }
    }
    public override bool holdByOwner
    {
        [Rva(0x12c78a0)] get { return default; }
    }
    public override bool overwriteHeight
    {
        [Rva(0x12c7900)] get { return default; }
    }
    public override float heightOffset
    {
        [Rva(0x12c7840)] get { return default; }
    }
    public override float delayToRecycle
    {
        [Rva(0x12c77e0)] get { return _delayToFinish; }
    }
    [Rva(0x12c7700)] [Visual] public EmptyEffect() { }
}
