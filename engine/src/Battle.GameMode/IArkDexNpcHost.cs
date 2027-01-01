using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.GameMode;

public partial interface IArkDexNpcHost
{
    List<NpcDeploySlot> BuildNpcSlotsFromPlayer(Torappu.Battle.ArkDex.ArkDexParticipantData participant, LevelData levelData);
    ArkDexQuadrantManager GetQuadrantManager();
}
