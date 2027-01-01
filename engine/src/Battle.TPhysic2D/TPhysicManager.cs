using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.TPhysic2D;

public partial class TPhysicManager
{
    public TDynamicTree<BObject> m_enemyTree;
    public TDynamicTree<BObject> m_characterTree;

    public TDynamicTree<BObject> enemyTree
    {
        [Rva(0x52e660)] get { return m_enemyTree; }
    }
    [Rva(0xbc12e0)] public void CreateProxy(TAABB aabb, BObject obj) { if (obj is Character) {m_characterTree.CreateProxy(aabb,obj);return;} if (obj is Enemy) {m_enemyTree.CreateProxy(aabb,obj);return;} Debug.LogError(string.Format("TPhysicManager.CreateProxy: Unsupported object type {0}",obj.GetType())); }
    [Rva(0xbc1180)] public bool ContainsProxy(BObject obj) { if (obj is Character) return m_characterTree.m_userDataMap.ContainsKey(obj); if (obj is Enemy) return m_enemyTree.m_userDataMap.ContainsKey(obj); return false; }
    [Rva(0xbc1640)] public bool MoveProxy(BObject data, TAABB taabb, Vector2 displacement) { if (data is Character) {return m_characterTree.MoveProxy(data,taabb,displacement);} if (data is Enemy) {return m_enemyTree.MoveProxy(data,taabb,displacement);} Debug.LogError(string.Format("TPhysicManager.MoveProxy: Unsupported object type {0}",data.GetType()));return false; }
    [Rva(0xbc14a0)] public void DestroyProxy(BObject data) { if (data is Character) {m_characterTree.DestroyProxy(data);return;} if (data is Enemy) {m_enemyTree.DestroyProxy(data);return;} Debug.LogError(string.Format("TPhysicManager.DestroyProxy: Unsupported object type {0}",data.GetType())); }
    [Rva(0xbc1820)] public void OnInit() { throw new NoImpl(0xbc1820); }
    [Rva(0xbc1880)] public void OnRelease() { throw new NoImpl(0xbc1880); }
    [Rva(0xbc1b70)] public void QueryEntity(TAABB aabb, List<Entity> retList) { throw new NoImpl(0xbc1b70); }
    [Rva(0xbc18e0)] public void QueryCharacter(TAABB aabb, List<Entity> retList) { throw new NoImpl(0xbc18e0); }
    [Rva(0xbc1a50)] public void QueryEnemy(TAABB aabb, List<Entity> retList) { throw new NoImpl(0xbc1a50); }
    [Rva(0xbc1ac0)] public void QueryEntity(TCircle circle, List<Entity> retList) { throw new NoImpl(0xbc1ac0); }
    [Rva(0xbc1950)] public void QueryCharacter(TCircle circle, List<Entity> retList) { throw new NoImpl(0xbc1950); }
    [Rva(0xbc19d0)] public void QueryEnemy(TCircle circle, List<Entity> retList) { throw new NoImpl(0xbc19d0); }
    [Rva(0xbc1c10)] public TPhysicManager() { throw new NoImpl(0xbc1c10); }
}
