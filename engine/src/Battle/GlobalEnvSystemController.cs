using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class GlobalEnvSystemController : IDisposable
{
    public Dictionary<string, GlobalEnvSystem> m_globalEnvSystems;
    public List<GlobalEnvSystem> m_globalEnvSystemsTickList;
    public Func<string, GlobalEnvSystem> m_envSystemLoader;
    public bool m_isInited;

    [Rva(0x7b3490)] public void InitIfNot(Func<string, GlobalEnvSystem> envSysLoader) { throw new NoImpl(0x7b3490); }
    [Rva(0x7b2ea0)] public void CreateAndInitGlobalEnvSystem(IList<GlobalEnvSystemData> globalEnvSystemData) { throw new NoImpl(0x7b2ea0); }
    [Rva(0x7b30b0)] public void CreateAndInitGlobalEnvSystem(GlobalEnvSystemData envSystemData) { throw new NoImpl(0x7b30b0); }
    [Rva(0x7b3820)] public void PostInit() { throw new NoImpl(0x7b3820); }
    [Rva(0x7b3510)] public void OnTutorialCommand(Torappu.AVG.Command command) { throw new NoImpl(0x7b3510); }
    [Rva(0x7b36a0)] public void OnTutorialStoryEnd() { throw new NoImpl(0x7b36a0); }
    [Rva(0x7b3d40)] public void Tick(FP deltaTime) { if (m_globalEnvSystems == null || m_globalEnvSystems.Count == 0) return;
        m_globalEnvSystemsTickList.Clear();
        foreach (var entry in m_globalEnvSystems) m_globalEnvSystemsTickList.Add(entry.Value);
        foreach (var system in m_globalEnvSystemsTickList) system.OnTick(deltaTime);
        for (int index = m_globalEnvSystemsTickList.Count - 1; index >= 0; --index)
        {
            var system = m_globalEnvSystemsTickList[index];
            if (system.CanAutoDispose()) RemoveGlobalSystem(system);
        }
        m_globalEnvSystemsTickList.Clear(); }
    [Rva(0x7b3c50)] public void RemoveGlobalSystem(string key) { throw new NoImpl(0x7b3c50); }
    [Rva(0x7b3b70)] public void RemoveGlobalSystem(GlobalEnvSystem envSystem) { throw new NoImpl(0x7b3b70); }
    [Rva(0x7b39a0)] public void RemoveAll() { throw new NoImpl(0x7b39a0); }
    [Rva(0x7b3130)] public void Dispose() { throw new NoImpl(0x7b3130); }
    [Rva(0x7b31c0)] public GlobalEnvSystem GetEnvSystemByKey(string key, bool tryRuntimeLoad, Blackboard blackboard)
    {
        if (m_globalEnvSystems.TryGetValue(key, out var system)) return system;
        if (!tryRuntimeLoad) return null;

        var data = new GlobalEnvSystemData
        {
            prefabKey = key,
            blackboard = blackboard ?? new Blackboard()
        };
        system = _CreateAndInitGlobalEnvSystem(data);
        if (system != null) system.OnPostInit();
        if (system != null && !system.allowAutoLoad)
            DLog.LogError(LogChannel.BATTLE, HGString.Format("Load globalEnvSystem runtime, but [{0}] is not marked as allowAutoLoad.", key));
        return system;
    }
    [Rva(0x7b41c0)] public bool TryGetEnvSystemByKey(string key, out GlobalEnvSystem envSystem) { throw new NoImpl(0x7b41c0); }
    public T GetEnvSystemManager<T>() where T : GlobalEnvSystem.EnvManager
    {
        foreach (var pair in m_globalEnvSystems)
        {
            var manager = pair.Value.GetManager<T>();
            if (manager != null) return manager;
        }
        return null;
    }
    public bool TryGetEnvSystemManagerByKey<T>(string key, out T manager) where T : GlobalEnvSystem.EnvManager { throw new NoImpl(0x0); }
    public T GetEnvSystemManagerByKey<T>(string key, bool allowRuntimeLoad) where T : GlobalEnvSystem.EnvManager { throw new NoImpl(0x0); }
    [Rva(0x7b4400)] public GlobalEnvSystem _RuntimeCreateAndInitGlobalEnvSystem(string prefabKey, Blackboard blackboard) { throw new NoImpl(0x7b4400); }
    [Rva(0x7b4270)] public GlobalEnvSystem _CreateAndInitGlobalEnvSystem(GlobalEnvSystemData envSystemData) { throw new NoImpl(0x7b4270); }
    [Rva(0x7b4570)] public GlobalEnvSystemController() { throw new NoImpl(0x7b4570); }
}
