using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public abstract partial class PlayerDeltaResponse : IPlayerPushMsgResponse
{
    public PlayerDataDelta playerDataDelta;
    public List<PlayerPushMessage> pushMessage;

    [Rva(0x523c40)] public List<PlayerPushMessage> AchievePushMessages() { return pushMessage; }
    [Rva(0x2152a30)] public PlayerDeltaResponse() { throw new NoImpl(0x2152a30); }
}
