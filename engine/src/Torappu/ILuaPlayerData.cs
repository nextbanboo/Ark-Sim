using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface ILuaPlayerData
{
    void ExportSetData(XLua.LuaTable luaData);
}
