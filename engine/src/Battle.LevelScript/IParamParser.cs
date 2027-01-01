using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial interface IParamParser
{
    ParamRealType[] paramRealTypeMask { get; }
    ParamRealType[] paramListRealTypeMask { get; }
    Type systemType { get; }
    Type systemListType { get; }
    int lengthPerItem { get; }
    ParamRealType paramRealType { get; }
    ParamRealType paramListRealType { get; }
    void SetRaw(ParamValue paramValue, object value);
    int GetListItemLength(ParamValue paramValue);
    ParamVariable ToVariable(ParamValue paramValue);
    Type GetSystemType(ParamRealType valueType);
    object GetOrNewValueObject(ParamValue paramValue);
    void ToStringSingle(ParamValue paramValue, out string result, bool force);
    void ToStringList(ParamValue paramValue, List<string> resultList);
}
