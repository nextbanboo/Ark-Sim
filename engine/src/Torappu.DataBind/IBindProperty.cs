using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DataBind;

public partial interface IBindProperty
{
    void Update(DataBindSystem system);
    object GetUntypedValue();
    void LuaDataBinder_AddOrRemove(LuaDataBinder binder, bool add);
}
