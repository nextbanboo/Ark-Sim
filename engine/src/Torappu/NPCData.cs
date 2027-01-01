using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class NPCData
{
    public string npcId;
    public string name;
    public string appellation;
    public ProfessionCategory profession;
    public List<string> illustList;
    public List<string> designerList;
    public string cv;
    public string displayNumber;
    public string nationId;
    public string groupId;
    public string teamId;
    public IllustNPCResType resType;
    public bool npcShowAudioInfoFlag;
    public Dictionary<string, NPCUnlock> unlockDict;

    public string minPowerId
    {
        [Rva(0x2471350)] get { throw new NoImpl(0x2471350); }
    }
    [Rva(0x2471330)] public string GetPowerIdByLevel(HandbookTeamDB.PowerLevel level) { throw new NoImpl(0x2471330); }
    [Rva(0x52acc0)] public NPCData() { }
}
