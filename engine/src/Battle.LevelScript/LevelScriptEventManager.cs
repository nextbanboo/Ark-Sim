using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class LevelScriptEventManager
{
    public Dictionary<string, LevelScriptTriggerRefSet> m_levelScriptEventTriggerDict;
    public LevelEventTriggerDict m_levelEventTriggerDict;
    public List<ObjectPtr<EventActionTrigger>> m_eventActionExecutingList;

    [Rva(0xd72840)] public void RegisterTriggerFromLevelScript(string scriptPtr, List<ObjectPtr<EventActionTrigger>> triggerList, ActionContext context) { throw new NoImpl(0xd72840); }
    [Rva(0xd73ef0)] public void _OnAfterLevelScriptTriggerRegistered(string scriptPtr, ActionContext context) { throw new NoImpl(0xd73ef0); }
    [Rva(0xd72d70)] public void UnregisterTriggerFromLevelScript(string scriptPtr, List<ObjectPtr<EventActionTrigger>> triggerList, ActionContext context) { throw new NoImpl(0xd72d70); }
    [Rva(0xd73d80)] public LevelScriptTriggerRefSet _GetLevelScriptTriggerRefSet(string key) { throw new NoImpl(0xd73d80); }
    [Rva(0xd71bd0)] public bool HasLevelEventTrigger(GameLevelEvent e) { if (!m_levelEventTriggerDict.TryGetValue(e,out var set) || set.fromLevelScriptDict.Count == 0) return false; foreach (var list in set.fromLevelScriptDict.Values) foreach (var pointer in list) { var trigger=pointer.Lock(); if (trigger != null && trigger.isActive) return true; } return false; }
    [Rva(0xd720c0)] public void RaiseLevelEvent(GameLevelEvent e, EventParams eventParams) { if (!HasLevelEventTrigger(e) || !m_levelEventTriggerDict.TryGetValue(e, out var set)) return; foreach (var list in set.fromLevelScriptDict.Values) for (int i = list.Count - 1; i >= 0; --i) { var ptr = list[i]; var trigger = ptr.Lock(); if (trigger != null && trigger.TryInvoke((uint)e, eventParams)) { trigger.ManualTick(); if (ptr.isValid) { if (trigger.isFinished) trigger.Dispose(); else m_eventActionExecutingList.Add(trigger); } } } }
    [Rva(0xd72480)] public void RaiseScriptEvent(string e, EventParams eventParams) { throw new NoImpl(0xd72480); }
    [Rva(0xd72000)] public void RaiseLevelEvent(string e, EventParams eventParams) { RaiseLevelEvent(GameLevelEventUtils.GetEnum(e),eventParams); }
    [Rva(0xd71f80)] public void OnTick(FP deltaTime) { _EventActionSequenceThreadLogicTick(deltaTime); }
    [Rva(0xd73b80)] public void _EventActionSequenceThreadLogicTick(FP deltaTime) { for (int i=m_eventActionExecutingList.Count - 1; i>=0; --i) { var pointer=m_eventActionExecutingList[i]; var ex=pointer.Lock(); if (ex == null) { m_eventActionExecutingList.RemoveAt(i); continue; } if (!ex.isFinished) { ex.Tick(deltaTime); if (!pointer.isValid) { m_eventActionExecutingList.RemoveAt(i); continue; } if (!ex.isFinished) continue; } ex.Dispose(); m_eventActionExecutingList.RemoveAt(i); } for (int i=m_eventActionExecutingList.Count - 1; i>=0; --i) { var ex=m_eventActionExecutingList[i].Lock(); if (ex != null) ex.ticked = false; } }
    [Rva(0xd73780)] public void _DoCheckEventActionTriggerList(string eventKey, EventParams eventParams, List<ObjectPtr<EventActionTrigger>> triggerList) { throw new NoImpl(0xd73780); }
    [Rva(0xd73980)] public void _DoCheckEventActionTriggerList(uint eventKeyEnum, EventParams eventParams, List<ObjectPtr<EventActionTrigger>> triggerList) { throw new NoImpl(0xd73980); }
    [Rva(0xd71f20)] public void OnRelease() { throw new NoImpl(0xd71f20); }
    [Rva(0xd73280)] public void _ClearAllTrigger() { throw new NoImpl(0xd73280); }
    [Rva(0xd742a0)] public LevelScriptEventManager() { throw new NoImpl(0xd742a0); }

    public partial class LevelScriptTriggerRefSet
    {
        public Dictionary<string, List<ObjectPtr<EventActionTrigger>>> scriptEventTriggerDict;

        [Rva(0x52acc0)] public LevelScriptTriggerRefSet() { }
    }

    public partial class LevelEventTriggerDict : Dictionary<GameLevelEvent, LevelEventTriggerDict.Set>
    {
        public Dictionary<string, HashSet<GameLevelEvent>> levelScript2LevelEventSet;

        [Rva(0xd6fe40)] public void RegisterFromLevelScript(GameLevelEvent eventKey, string scriptPtr, EventActionTrigger trigger) { throw new NoImpl(0xd6fe40); }
        [Rva(0xd70170)] public void UnregisterFromLevelScriptAll(string levelScriptPtr) { throw new NoImpl(0xd70170); }
        [Rva(0xd6fbb0)] public void ClearAll() { throw new NoImpl(0xd6fbb0); }
        [Rva(0xd70360)] public LevelEventTriggerDict() { throw new NoImpl(0xd70360); }

        public partial class Set
        {
            public Dictionary<string, List<ObjectPtr<EventActionTrigger>>> fromLevelScriptDict;

            [Rva(0xd834f0)] public List<ObjectPtr<EventActionTrigger>> TryGetValueFromLevelScriptDict(string scriptPtr) { throw new NoImpl(0xd834f0); }
            [Rva(0xd83420)] public void RemoveFromLevelScriptDict(string levelScriptPtr) { throw new NoImpl(0xd83420); }
            [Rva(0xd835d0)] public Set() { throw new NoImpl(0xd835d0); }
        }
    }
}
