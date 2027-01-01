using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamParserString : ParamParser<string>
{
    public override ParamRealType[] paramRealTypeMask { get; }
    public override ParamValueType[] paramValueTypeMask { get; }
    public override ParamRealType[] paramListRealTypeMask { get; }
    public override ParamValueType[] paramListValueTypeMask { get; }
    public override int lengthPerItem
    {
        [Rva(0x841b90)] get { return 1; }
    }
    [Rva(0xd7a620)] public override string ValueAtIndexGetter(ParamValue paramValue, int index) { throw new NoImpl(0xd7a620); }
    [Rva(0xd7a6f0)] public override void ValueAtIndexSetter(ParamValue paramValue, string value, int index) { throw new NoImpl(0xd7a6f0); }
    [Rva(0xd7a5b0)] public override string ToStringPerItem(ParamValue paramValue, int itemIndex) { throw new NoImpl(0xd7a5b0); }
    [Rva(0xd7a740)] public ParamParserString() { paramRealTypeMask = new[] { ParamRealType.String }; paramValueTypeMask = new[] { ParamValueType.String }; paramListRealTypeMask = new[] { ParamRealType.StringList }; paramListValueTypeMask = new[] { ParamValueType.StringList }; }
}
