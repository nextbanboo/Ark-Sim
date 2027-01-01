using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public partial interface ITableDataType
{
    Type GetDataType();
}
