using Torappu;
using Torappu.Battle;

// The original really is in the global namespace
public partial struct EnemyPtr
{
    public ObjectPtr<Enemy> m_enemyPtr;

    [Rva(0x539a00)] public EnemyPtr(ObjectPtr<Enemy> enemy) { m_enemyPtr = enemy; }
    [Rva(0x5470a0)] public Enemy GetEnemy() { var enemy = m_enemyPtr.Lock(); if (enemy == null) { UnityEngine.DLog.LogError("EnemyPtr is null"); return null; } return enemy; }
}
