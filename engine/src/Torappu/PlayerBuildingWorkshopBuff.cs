using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingWorkshopBuff
{
    public ListDict<string, float> rate;
    public ListDict<string, Dictionary<string, float>> apRate;
    public List<Frate> frate;
    public ListDict<string, int> goldFree;
    public Cost cost;
    public CostRe costRe;
    public CostFormula costFormula;
    public CostForce costForce;
    public CostDevide costDevide;

    [Rva(0x22522a0)] public PlayerBuildingWorkshopBuff() { throw new NoImpl(0x22522a0); }

    public partial class Cost
    {
        public string type;
        public long limit;
        public long reduction;

        [Rva(0x52acc0)] public Cost() { }
    }

    public partial class CostRe
    {
        public string type;
        public long from;
        public long change;

        [Rva(0x52acc0)] public CostRe() { }
    }

    public partial class CostFormula
    {
        public List<string> formulaIds;
        public long reduction;

        [Rva(0x52acc0)] public CostFormula() { }
    }

    public partial class CostForce
    {
        public string type;
        public long cost;

        [Rva(0x52acc0)] public CostForce() { }
    }

    public partial class CostDevide
    {
        public string type;
        public long limit;
        public long denominator;

        [Rva(0x52acc0)] public CostDevide() { }
    }

    public partial class Frate
    {
        public string fid;
        public float rate;

        [Rva(0x52acc0)] public Frate() { }
    }
}
