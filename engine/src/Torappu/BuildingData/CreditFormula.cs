using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class CreditFormula
    {
        public ListDict<int, ValueModel> initiative;
        public ListDict<int, ValueModel> passive;

        [Rva(0x2468460)] public CreditFormula() { throw new NoImpl(0x2468460); }

        public partial class ValueModel
        {
            public int basic;
            public int addition;

            [Rva(0x52acc0)] public ValueModel() { }
        }
    }
}
