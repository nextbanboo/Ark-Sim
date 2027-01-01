using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RiftConst
{
    public int refreshRate;
    public string randomDungeonId;
    public string huntDungeonId;
    public string subTargetRewardId;
    public string preyQuestRewardId;
    public SandboxV2SeasonType dungeonSeasonId;
    public string fixedDungeonTypeName;
    public string randomDungeonTypeName;
    public string preyDungeonTypeName;
    public string noTeamDescription;
    public string noTeamName;
    public string noTeamBackgroundId;
    public string noTeamSmallIconId;
    public string noTeamBigIconId;
    public string messengerEnemyId;
    public int riftRushEnemyGroupLimit;
    public int riftRushSpawnCd;

    [Rva(0x236acd0)] public bool ShouldSerializehuntDungeonId() { throw new NoImpl(0x236acd0); }
    [Rva(0x2372ba0)] public bool ShouldSerializepreyQuestRewardId() { throw new NoImpl(0x2372ba0); }
    [Rva(0xd83210)] public bool ShouldSerializepreyDungeonTypeName() { throw new NoImpl(0xd83210); }
    [Rva(0x52acc0)] public SandboxV2RiftConst() { }
}
