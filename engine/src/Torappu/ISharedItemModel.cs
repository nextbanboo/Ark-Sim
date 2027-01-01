using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface ISharedItemModel
{
    ItemType GetItemType();
    string GetItemId();
    int GetItemCount();
    void SetItemCount(int count);
}
