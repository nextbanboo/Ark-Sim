using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface IFinishBattleServiceConfig
{
    int overrideMaxRetryCount { get; }
    void SendFinishBattleService(IFinishBattleServiceSender input, bool isRetry);
    object TouchReqService();
    object TouchPostService();
}
