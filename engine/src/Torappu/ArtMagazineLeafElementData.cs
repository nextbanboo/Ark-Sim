using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArtMagazineLeafElementData
{
    public string id;
    public ItemType type;
    public int sub;
    public List<float> pos;
    public float scale;

    [Rva(0x52acc0)] public ArtMagazineLeafElementData() { }
}
