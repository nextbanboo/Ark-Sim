using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerArtMagazineLeafData : ArtMagazineLeafData
{
    public long getTs;
    public int version;

    [Rva(0x52c1d0)] public PlayerArtMagazineLeafData() { throw new NoImpl(0x52c1d0); }
}
