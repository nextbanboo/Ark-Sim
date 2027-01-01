using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class MissionPlayerDataGroup : Dictionary<string, Dictionary<string, MissionPlayerState>>
{
    public Dictionary<string, MissionPlayerState> Main
    {
        [Rva(0x224b350)] get { throw new NoImpl(0x224b350); }
    }
    public Dictionary<string, MissionPlayerState> Sub
    {
        [Rva(0x224b470)] get { throw new NoImpl(0x224b470); }
    }
    public Dictionary<string, MissionPlayerState> Guide
    {
        [Rva(0x224b2c0)] get { throw new NoImpl(0x224b2c0); }
    }
    public Dictionary<string, MissionPlayerState> GuideV3
    {
        [Rva(0x224b230)] get { throw new NoImpl(0x224b230); }
    }
    public Dictionary<string, MissionPlayerState> Activity
    {
        [Rva(0x224b110)] get { throw new NoImpl(0x224b110); }
    }
    public Dictionary<string, MissionPlayerState> Daily
    {
        [Rva(0x224b1a0)] get { throw new NoImpl(0x224b1a0); }
    }
    public Dictionary<string, MissionPlayerState> Weekly
    {
        [Rva(0x224b500)] get { throw new NoImpl(0x224b500); }
    }
    public Dictionary<string, MissionPlayerState> OpenServer
    {
        [Rva(0x224b3e0)] get { throw new NoImpl(0x224b3e0); }
    }
    public Dictionary<string, MissionPlayerState> retro
    {
        [Rva(0x224b590)] get { throw new NoImpl(0x224b590); }
    }
    public Dictionary<string, MissionPlayerState> specialOperator
    {
        [Rva(0x224b6b0)] get { throw new NoImpl(0x224b6b0); }
    }
    public Dictionary<string, MissionPlayerState> specialOperatorWeekly
    {
        [Rva(0x224b620)] get { throw new NoImpl(0x224b620); }
    }
    [Rva(0x224b060)] public Dictionary<string, MissionPlayerState> GetMissionByType(string missionType) { throw new NoImpl(0x224b060); }
    [Rva(0x224b0d0)] public MissionPlayerDataGroup() { throw new NoImpl(0x224b0d0); }
}
