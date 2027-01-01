using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexNpcInfoData
{
    public int npcId;
    public string strategyGroupId;
    public string name;
    public string avatarId;
    public int npcProb;
    public PlayerAvatarGroupType avatarType;
    public string nameCardSkinId;
    public int nameCardSkinTmplId;

    [Rva(0x52acc0)] public ArkdexNpcInfoData() { }
}
