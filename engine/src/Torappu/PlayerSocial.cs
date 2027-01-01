using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSocial
{
    public string yesterdayCrisisSeasonId;
    public string yesterdayCrisisV2SeasonId;
    public List<PlayerFriendAssist> assistCharList;
    public PlayerSocialReward yesterdayReward;
    public PlayerMedalBoard medalBoard;
    public List<PlayerMedalBoard> medalBoardList;
    public int starFriendFlag;

    [Rva(0x225fdd0)] public PlayerSocial() { throw new NoImpl(0x225fdd0); }
}
