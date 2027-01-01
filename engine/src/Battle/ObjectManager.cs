using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ObjectManager
{
    public PriorityQueue<BObject> m_objects;
    public List<BObject> m_cachedList;

    public UnorderedArray<Projectile> projectiles { get; set; }
    [Rva(0x95bc50)] public ObjectManager(int capacity) { throw new NoImpl(0x95bc50); }
    [Rva(0x95ba10)] public void Register(BObject obj) { m_objects.Add(obj); var p = obj as Projectile; if (p != null) projectiles.Add(p); }
    [Rva(0x95bb30)] public void Unregister(BObject obj) { var p = obj as Projectile; if (p != null) projectiles.Remove(p); m_objects.Remove(obj); }
    [Rva(0x95b4c0)] public void Clear() { throw new NoImpl(0x95b4c0); }
    [Rva(0x95b5b0)] public void OnFixedUpdate(FP deltaTime, HashSet<PlayerSide> inactivePlayers) { int n = m_objects.count; m_cachedList.Clear(); for (int i = 0; i < n; i++) if (m_objects[i].validAndBorned && !inactivePlayers.Contains(m_objects[i].playerSide)) m_cachedList.Add(m_objects[i]); int count = m_cachedList.Count; for (int i = 0; i < count; ++i) m_cachedList[i].OnTick(deltaTime); }
    [Rva(0x95b7e0)] public void OnLateFixedUpdate(FP deltaTime, HashSet<PlayerSide> inactivePlayers) { int n = m_objects.count; m_cachedList.Clear(); for (int i = 0; i < n; i++) if (m_objects[i].validAndBorned && !inactivePlayers.Contains(m_objects[i].playerSide)) m_cachedList.Add(m_objects[i]); int count = m_cachedList.Count; for (int i = 0; i < count; ++i) m_cachedList[i].OnLateTick(deltaTime); }
    protected ObjectManager() { } // Placeholder: for subclasses and for loading snapshots
}
