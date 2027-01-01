using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class LevelScriptData
{
    public string key;
    public List<Torappu.Battle.LevelScript.ActionHeader> headerList;
    public List<Torappu.Battle.LevelScript.LevelScriptActionBase> actionList;
    public List<Torappu.Battle.LevelScript.GetterNodeBase> getterList;
    public Torappu.Battle.LevelScript.ParamListForGraph tempValues;

    [Rva(0xb78010)] public LevelScriptData() { throw new NoImpl(0xb78010); }
}
