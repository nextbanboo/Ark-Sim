using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DataBind;

public partial interface IDataBinder
{
    void OnValueChanged(object property);
}
