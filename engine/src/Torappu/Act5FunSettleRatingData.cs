using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act5FunSettleRatingData
{
    public int minRating;
    public int maxRating;
    public string ratingDesc;

    [Rva(0x52acc0)] public Act5FunSettleRatingData() { }
}
