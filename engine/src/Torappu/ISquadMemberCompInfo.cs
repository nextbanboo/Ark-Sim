using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface ISquadMemberCompInfo
{
    IEnumerator<KeyValuePair<string, PlayerSquadTmpl>> ExtraTmplInfo();
    int ExtraTmplCount();
    string GetDefaultEquipId();
}
