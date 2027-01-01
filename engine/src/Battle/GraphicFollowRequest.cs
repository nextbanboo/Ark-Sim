using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct GraphicFollowRequest
{
    public IGraphicFollowSource source;
    public ObjectPtr<BObject> tokenSource;
    public int priority;
    public GraphicFollowPolicy policy;
    public bool restoreOnEnd;
    public bool faceToMoveDirection;

}
