using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingMeetingClue
{
    public string id;
    public string type;
    public int number;
    public int uid;
    public string nickNum;
    public string name;
    public List<PlayerBuildingMeetingClueChar> chars;
    public int inUse;
    public long ts;

    [Rva(0x2251800)] public PlayerBuildingMeetingClue() { throw new NoImpl(0x2251800); }
}
