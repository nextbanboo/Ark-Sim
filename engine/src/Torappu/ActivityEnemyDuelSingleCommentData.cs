using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelSingleCommentData
{
    public string commentId;
    public int priority;
    public string template;
    public List<string> param;
    public string commentText;

    [Rva(0x52acc0)] public ActivityEnemyDuelSingleCommentData() { }
}
