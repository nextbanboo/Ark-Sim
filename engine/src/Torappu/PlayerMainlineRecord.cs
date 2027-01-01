using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerMainlineRecord
{
    public Dictionary<string, int> record;
    public List<ItemBundle> cache;
    public Dictionary<string, PlayerZoneRecordMissionData> additionalMission;
    public Dictionary<string, PlayerMissionArchive> missionArchive;
    public PlayerMainlineExplore explore;
    public PlayerMainlineClue clue;

    [Rva(0x225b620)] public PlayerMainlineRecord() { throw new NoImpl(0x225b620); }
}
