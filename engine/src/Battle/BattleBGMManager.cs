using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleBGMManager : IDisposable
{
    public List<IBattleBGMModule> m_modules;
    public IBattleBGMModule m_defaultModule;
    public Coroutine m_stopModuleCoroutine;

    [Rva(0x68f090)] public BattleBGMManager() { throw new NoImpl(0x68f090); }
    [Rva(0x68ed00)] public void Play(string signal, string subSignal, IBattleBGMModule module) { throw new NoImpl(0x68ed00); }
    [Rva(0x68e0a0)] public void NotifyPlayByModule(IBattleBGMModule module, BattleBGMInfo info) { throw new NoImpl(0x68e0a0); }
    [Rva(0x68e690)] public void NotifyStopByModule(IBattleBGMModule module, BattleBGMInfo info) { throw new NoImpl(0x68e690); }
    [Rva(0x68ee20)] public void _RegisterModule(IBattleBGMModule module) { throw new NoImpl(0x68ee20); }
    [Rva(0x68eee0)] public IEnumerator _StopModuleAfterMaxPlayTime(IBattleBGMModule module, BattleBGMInfo info) { throw new NoImpl(0x68eee0); }
    [Rva(0x68eff0)] public void _UnregisterModule(IBattleBGMModule module) { throw new NoImpl(0x68eff0); }
    [Rva(0x68de90)] public void Dispose() { foreach (var m in m_modules) if (m != null) m.Dispose(); m_modules.Clear(); m_defaultModule = null; if (m_stopModuleCoroutine != null && BattleController.hasInstance) { BattleController.instance.StopCoroutine(m_stopModuleCoroutine); m_stopModuleCoroutine = null; } }

    public partial struct BattleBGMInfo
    {
        public string duckingBankName;
        public bool useMaxTime;
        public float maxTime;

    }
}
