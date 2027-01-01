using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArtMagazineLeafData
{
    public string leafId;
    public List<ArtMagazineLeafElementData> decorList;
    public ArtMagazineLeafElementData charSkin;

    [Rva(0x52acc0)] public ArtMagazineLeafData() { }
}
