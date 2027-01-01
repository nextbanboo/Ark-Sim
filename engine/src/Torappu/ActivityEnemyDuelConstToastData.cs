using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelConstToastData
{
    public string createRoomAliveFailed;
    public string joinRoomAliveFailed;
    public string roomIdFormatError;
    public string emptyRoomId;
    public string noRoom;
    public string continuousClicks;
    public string matchAliveFailed;
    public string serverOverloaded;
    public string matchTimeout;
    public string unlockMultiMode;
    public string unlockRoomMode;
    public string addFriendInRoom;
    public string roomIdCopySuccess;
    public string entryModeLock;

    [Rva(0x52acc0)] public ActivityEnemyDuelConstToastData() { }
}
