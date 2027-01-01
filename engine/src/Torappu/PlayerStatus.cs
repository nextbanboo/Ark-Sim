using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerStatus : Torappu.UI.IPlayerStatus
{
    public string nickName;
    public string nickNumber;
    public string serverName;
    public int ap;
    public DateTime lastApAddTime;
    public DateTime lastRefreshTs;
    public DateTime lastOnlineTs;
    public int level;
    public int exp;
    public int maxAp;
    public int practiceTicket;
    public long gold;
    public int diamondShard;
    public int recruitLicense;
    public int gachaTicket;
    public int tenGachaTicket;
    public int instantFinishTicket;
    public int hggShard;
    public int lggShard;
    public int classicShard;
    public int socialPoint;
    public int buyApRemainTimes;
    public bool apLimitUpFlag;
    public int classicGachaTicket;
    public int classicTenGachaTicket;
    public long registerTs;
    public string secretary;
    public string secretarySkinId;
    public bool secretarySkinSp;
    public string resume;
    public PlayerBirthday birthday;
    public DateTime monthlySubscriptionEndTime;
    public DateTime monthlySubscriptionStartTime;
    public int progress;
    public string mainStageProgress;
    public AvatarInfo avatar;
    public VoiceLangType globalVoiceLan;
    public int iosDiamond;
    public int androidDiamond;
    public int payDiamond;
    public int freeDiamond;
    public Dictionary<string, bool> flags;
    public List<PlayerFriendAssist> friendAssist;

    public int diamond
    {
        [Rva(0x22608d0)] get { throw new NoImpl(0x22608d0); }
    }
    [Rva(0x2260460)] public string GetNickNameWithNumber() { throw new NoImpl(0x2260460); }
    [Rva(0x2260400)] public AvatarInfo GetAvatarInfo() { throw new NoImpl(0x2260400); }
    [Rva(0x2260510)] public string GetSecretarySkinId() { throw new NoImpl(0x2260510); }
    [Rva(0x2260570)] public bool GetSecretarySkinSp() { throw new NoImpl(0x2260570); }
    [Rva(0x22605d0)] public PlayerStatus() { throw new NoImpl(0x22605d0); }
}
