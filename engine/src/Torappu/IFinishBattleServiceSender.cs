using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface IFinishBattleServiceSender
{
    void SendFinishBattleService<TRequest, TResponse>(string serviceCode, TRequest request, bool isRetry) where TRequest : CommonFinishBattleRequest, new() where TResponse : CommonFinishBattleResponse;
    TRequest ParseCommonFinishBattleRequest<TRequest>() where TRequest : CommonFinishBattleRequest, new();
    void RevFinishBattleResult(Torappu.SocketNetwork.Msg.RRPRespCode code, IFinishBattleResult result);
}
