using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FeverSystemManager : GlobalEnvSystem.EnvManager
{
    public string _feverStartEvent;
    public string _feverCharacterJoinEvent;
    public string _feverCharacterLeaveEvent;
    public List<FeverStepSetting> _feverSteps;
    public ListDict<string, int> m_feverCharacterSet;
    public FeverStatus m_data;

    public GameDataConsts.FeverGameData gameData
    {
        [Rva(0x884760)] get { throw new NoImpl(0x884760); }
    }
    public FeverStatus data
    {
        [Rva(0x884700)] get { return m_data; }
    }
    public bool isFeverFull
    {
        [Rva(0x884840)] get { throw new NoImpl(0x884840); }
    }
    [Rva(0x883d70)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x883d70); }
    [Rva(0x884230)] public void _DropFever() { throw new NoImpl(0x884230); }
    [Rva(0x8842f0)] public void _UpdateFeverStep() { throw new NoImpl(0x8842f0); }
    [Rva(0x8839b0)] public void MarkJoinFever(ObjectPtr<Entity> entity) { throw new NoImpl(0x8839b0); }
    [Rva(0x883b80)] public void MarkLeaveFever(ObjectPtr<Entity> entity) { throw new NoImpl(0x883b80); }
    [Rva(0x883f90)] public void TryActiveFever(Entity entity) { throw new NoImpl(0x883f90); }
    [Rva(0x883840)] public void AddFeverIfNotFull(Entity entityNullable, FP ferverValAdd) { throw new NoImpl(0x883840); }
    [Rva(0x8845c0)] public FeverSystemManager() { throw new NoImpl(0x8845c0); }

    public partial class FeverStatus
    {
        public bool inFever;
        public FP feverRemainingTime;
        public FP feverCollected;
        public int feverCharacterCount;
        public uint feverSourceInstanceId;

        [Rva(0x52acc0)] public FeverStatus() { }
    }

    public partial class FeverStepSetting
    {
        public int feverCharacterCount;
        public string feverStepEvent;

        [Rva(0x52acc0)] public FeverStepSetting() { }
    }
}
