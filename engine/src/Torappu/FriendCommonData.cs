using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class FriendCommonData : Torappu.UI.IPlayerStatus
{
    public string nickName;
    public string uid;
    public string serverName;
    public string nickNumber;
    public int level;
    public DateTime lastOnlineTime;
    public bool recentVisited;
    public AvatarInfo avatar;
    public string secretary;
    public string secretarySkinId;
    public bool secretarySkinSp;

    [Rva(0x2894370)] public AvatarInfo GetAvatarInfo() { throw new NoImpl(0x2894370); }
    [Rva(0x28943d0)] public string GetSecretarySkinId() { throw new NoImpl(0x28943d0); }
    [Rva(0x2894430)] public bool GetSecretarySkinSp() { throw new NoImpl(0x2894430); }
    [Rva(0x2894490)] public FriendCommonData() { throw new NoImpl(0x2894490); }
}
