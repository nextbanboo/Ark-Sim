using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeInitialReward
{
    public RoguelikeReward relic;
    public PlayerRoguelikePendingEvent.SceneContent scene;
    public RoguelikeReward recruit;

    [Rva(0x225d470)] public PlayerRoguelikeInitialReward() { throw new NoImpl(0x225d470); }
}
