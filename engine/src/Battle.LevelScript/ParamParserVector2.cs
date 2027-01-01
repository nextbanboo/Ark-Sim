using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamParserVector2 : ParamParser<Vector2>
{
    public override ParamRealType[] paramRealTypeMask { get; }
    public override ParamValueType[] paramValueTypeMask { get; }
    public override ParamRealType[] paramListRealTypeMask { get; }
    public override ParamValueType[] paramListValueTypeMask { get; }
    public override int lengthPerItem
    {
        [Rva(0x691cf0)] get { return 2; }
    }
    [Rva(0xd7a970)] public override Vector2 ValueAtIndexGetter(ParamValue paramValue, int index) { throw new NoImpl(0xd7a970); }
    [Rva(0xd7aae0)] public override void ValueAtIndexSetter(ParamValue paramValue, Vector2 value, int index) { throw new NoImpl(0xd7aae0); }
    [Rva(0xd7a880)] public override string ToStringPerItem(ParamValue paramValue, int itemIndex) { throw new NoImpl(0xd7a880); }
    [Rva(0xd7abd0)] public ParamParserVector2() { paramRealTypeMask = new[] { ParamRealType.Vector2 }; paramValueTypeMask = new[] { ParamValueType.FloatList }; paramListRealTypeMask = new[] { ParamRealType.Vector2List }; paramListValueTypeMask = new[] { ParamValueType.FloatList }; }
}
