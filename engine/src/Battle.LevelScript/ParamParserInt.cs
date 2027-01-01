using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamParserInt : ParamParser<int>
{
    public override ParamRealType[] paramRealTypeMask { get; }
    public override ParamValueType[] paramValueTypeMask { get; }
    public override ParamRealType[] paramListRealTypeMask { get; }
    public override ParamValueType[] paramListValueTypeMask { get; }
    public override int lengthPerItem
    {
        [Rva(0x841b90)] get { return 1; }
    }
    [Rva(0xd7a370)] public override int ValueAtIndexGetter(ParamValue paramValue, int index) { throw new NoImpl(0xd7a370); }
    [Rva(0xd7a430)] public override void ValueAtIndexSetter(ParamValue paramValue, int value, int index) { throw new NoImpl(0xd7a430); }
    [Rva(0xd7a320)] public override string ToStringPerItem(ParamValue paramValue, int itemIndex) { throw new NoImpl(0xd7a320); }
    [Rva(0xd7a470)] public ParamParserInt() { paramRealTypeMask = new[] { ParamRealType.Int }; paramValueTypeMask = new[] { ParamValueType.Int }; paramListRealTypeMask = new[] { ParamRealType.IntList }; paramListValueTypeMask = new[] { ParamValueType.IntList }; }
}
