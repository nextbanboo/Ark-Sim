using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Config;

public partial interface IDynGameConfig
{
    string ConfigName();
    bool DistinctChannel();
    bool DistinctPlatform();
    Type GetDataType();
    void SetData(object data);
}
