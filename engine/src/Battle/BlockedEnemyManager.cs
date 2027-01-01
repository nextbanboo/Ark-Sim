using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BlockedEnemyManager
{
    public int m_totalVolume;
    public List<Enemy> m_blockedEnemies;

    public int count
    {
        [Rva(0xb1cbd0)] get { throw new NoImpl(0xb1cbd0); }
    }
    public int totalVolume
    {
        [Rva(0x5223a0)] get { return m_totalVolume; }
    }
    public List<Enemy> exposedRawList
    {
        [Rva(0x523c50)] get { return m_blockedEnemies; }
    }
    public Enemy this[int index]
    {
        [Rva(0xb1cb70)] get { throw new NoImpl(0xb1cb70); }
        [Rva(0xb1cc10)] set { throw new NoImpl(0xb1cc10); }
    }
    [Rva(0xb1c6f0)] public void Add(Enemy enemy) { throw new NoImpl(0xb1c6f0); }
    [Rva(0xb1c9a0)] public bool Remove(Enemy enemy) { throw new NoImpl(0xb1c9a0); }
    [Rva(0xb1c7b0)] public void Clear() { throw new NoImpl(0xb1c7b0); }
    [Rva(0xb1c810)] public bool Contains(Enemy enemy) { throw new NoImpl(0xb1c810); }
    [Rva(0xb1c870)] public int GetRemainingVolume(int maxVolume) { throw new NoImpl(0xb1c870); }
    [Rva(0xb1c770)] public bool CheckVolumeNotExceeded(Enemy enemy, int maxVolume) { throw new NoImpl(0xb1c770); }
    [Rva(0xb1ca30)] public bool TryPickOneToRemoveIfVolumeExceeded(int newMaxVolume, out Enemy candidate) { throw new NoImpl(0xb1ca30); }
    [Rva(0xb1c880)] public void RecalculateVolume() { throw new NoImpl(0xb1c880); }
    [Rva(0xb1cae0)] public BlockedEnemyManager() { throw new NoImpl(0xb1cae0); }
}
