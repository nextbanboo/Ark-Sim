using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial interface IParamBindable
{
    ActionContext context { get; set; }
    Type paramType { get; }
    string bindingPath { get; }
    void ClearBind();
    bool Bind(ParamVariable variable);
}
