using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamParserFloat : ParamParser<float>
{
    public override ParamRealType[] paramRealTypeMask { get; }
    public override ParamValueType[] paramValueTypeMask { get; }
    public override ParamRealType[] paramListRealTypeMask { get; }
    public override ParamValueType[] paramListValueTypeMask { get; }
    public override int lengthPerItem
    {
        [Rva(0x841b90)] get { return 1; }
    }
    [Rva(0xd7a0d0)] public override float ValueAtIndexGetter(ParamValue paramValue, int index) { throw new NoImpl(0xd7a0d0); }
    [Rva(0xd7a1a0)] public override void ValueAtIndexSetter(ParamValue paramValue, float value, int index) { throw new NoImpl(0xd7a1a0); }
    [Rva(0xd7a080)] public override string ToStringPerItem(ParamValue paramValue, int itemIndex) { throw new NoImpl(0xd7a080); }
    [Rva(0xd7a1e0)] public ParamParserFloat() { paramRealTypeMask = new[] { ParamRealType.Float }; paramValueTypeMask = new[] { ParamValueType.Float }; paramListRealTypeMask = new[] { ParamRealType.FloatList }; paramListValueTypeMask = new[] { ParamValueType.FloatList }; }
}
