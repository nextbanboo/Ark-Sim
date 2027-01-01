using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamParserBool : ParamParser<bool>
{
    public override ParamRealType[] paramRealTypeMask { get; }
    public override ParamValueType[] paramValueTypeMask { get; }
    public override ParamRealType[] paramListRealTypeMask { get; }
    public override ParamValueType[] paramListValueTypeMask { get; }
    public override int lengthPerItem
    {
        [Rva(0x841b90)] get { return 1; }
    }
    [Rva(0xd79c70)] public override bool ValueAtIndexGetter(ParamValue paramValue, int index) { throw new NoImpl(0xd79c70); }
    [Rva(0xd79d40)] public override void ValueAtIndexSetter(ParamValue paramValue, bool value, int index) { throw new NoImpl(0xd79d40); }
    [Rva(0xd79be0)] public override string ToStringPerItem(ParamValue paramValue, int itemIndex) { throw new NoImpl(0xd79be0); }
    [Rva(0xd79d80)] public ParamParserBool() { paramRealTypeMask = new[] { ParamRealType.Bool }; paramValueTypeMask = new[] { ParamValueType.Bool }; paramListRealTypeMask = new[] { ParamRealType.BoolList }; paramListValueTypeMask = new[] { ParamValueType.BoolList }; }
}
