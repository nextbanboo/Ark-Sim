using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class BlockManager
{
    public BlockRadiusManager m_blockRadiusMgr;
    public BlockedEnemyManager m_blockedEnemyMgr;
    public PeriodicTicker m_findBlockeeTicker;
    public const int FIND_BLOCKEE_TICK = 3;
    public FilterUtil.FilterFuncWithVolumne m_cachedCheckBlockable;

    public int blockEnemyCnt
    {
        [Rva(0xb1c300)] get { return m_blockedEnemyMgr.m_blockedEnemies.Count; }
    }
    public IList<Enemy> exposedRawList
    {
        [Rva(0xb1c350)] get { return m_blockedEnemyMgr.m_blockedEnemies; }
    }
    public int totalVolume
    {
        [Rva(0x912620)] get { return m_blockedEnemyMgr.m_totalVolume; }
    }
    [Rva(0xb1b330)] public void SearchBlockee(IBlocker blocker, bool force) {
        if (!force && !m_findBlockeeTicker.isReady)
            return;
        m_findBlockeeTicker.Next();
        var entity = blocker.asEntity;
        int maxVolume = Math.Max(0, entity.blockCnt - m_blockedEnemyMgr.m_totalVolume);
        bool canBlock = blocker.blockMode == MotionMode.FLY ||
            (entity.rootTile != null && entity.rootTile.isMeleeBlockable);
        if (entity.isBlockFree || entity.isStunned || maxVolume < 1 || !canBlock)
            return;
        m_cachedCheckBlockable ??= new FilterUtil.FilterFuncWithVolumne(_CheckBlockable);
        if (Torappu.Config.RemoteConfig.instance.enableDynamicTree)
        {
            using (var candidates = BattleController.AllocateEntityList_DISPOSE())
            {
                var circle = blocker.blockCircle;
                circle.center = entity.worldPosition;
                BattleController.instance.physicManager.QueryEnemy(circle, candidates);
                using (var matches = FilterUtil.FilterWithVolume_DISPOSE(candidates, entity, maxVolume, m_cachedCheckBlockable))
                    for (int i = 0; i < matches.Count; ++i)
                        AddBlockee(blocker, (Enemy)matches[i]);
            }
        }
        else
        {
            var candidates = BattleController.instance.unitManager.typEnemies;
            using (var matches = FilterUtil.FilterWithVolumne_DISPOSE(candidates, entity, maxVolume, m_cachedCheckBlockable))
                for (int i = 0; i < matches.Count; ++i)
                    AddBlockee(blocker, (Enemy)matches[i]);
        }
    }
    [Rva(0xb1ad80)] public void AddBlockee(IBlocker blocker, Enemy enemy) { var be=blocker.asEntity;if(be==enemy)return;int limit=be.blockCnt;int occupied=m_blockedEnemyMgr.m_totalVolume;if(limit < enemy.blockVolume+occupied)return;var offset=BlockBalancer.CalculateBlockOffset(m_blockedEnemyMgr.m_blockedEnemies,enemy,blocker);offset=blocker.BlockeeOffsetPosSet(offset,enemy);if(enemy.RegisterBlocker(blocker,offset)&&enemy.alive){var mgr=m_blockedEnemyMgr;mgr.m_totalVolume+=enemy.blockVolume;mgr.m_blockedEnemies.Add(enemy);}blocker.OnBlockeeChanged(); }
    [Rva(0xb1bb70)] public void UpdateBlockees(IBlocker blocker) { int limit=blocker.asEntity.blockCnt;while(m_blockedEnemyMgr.m_totalVolume>limit){var list=m_blockedEnemyMgr.m_blockedEnemies;var e=list[list.Count-1];if(m_blockedEnemyMgr.m_blockedEnemies.Remove(e))m_blockedEnemyMgr.m_totalVolume-=e.blockVolume;e.UnregisterBlocker(blocker);blocker.OnBlockeeChanged();} }
    [Rva(0xb1b1f0)] public void RemoveBlockee(IBlocker blocker, Enemy enemy) { if(m_blockedEnemyMgr.m_blockedEnemies.Remove(enemy))m_blockedEnemyMgr.m_totalVolume-=enemy.blockVolume;enemy.UnregisterBlocker(blocker);blocker.OnBlockeeChanged(); }
    [Rva(0xb1be30)] public bool _CheckBlockable(Entity entity, Entity source, out FP weight, out int volume) { if(entity!=source && entity is Enemy e && source is IBlocker b && entity.side!=0 && (entity.side & b.blockSideMask)==entity.side && e.CheckBlockable(b) && e.blockVolume + m_blockedEnemyMgr.m_totalVolume <= source.blockCnt){var p=entity.mapPosition;var q=source.mapPosition;float dx=p.x-q.x,dy=p.y-q.y;weight=(FP)(dy*dy+dx*dx);volume=e.blockVolume;return true;}weight=(FP)0;volume=0;return false; }
    [Rva(0xb1bd20)] public static bool _CheckBlockMask(Entity entity, IBlocker iBlocker) { throw new NoImpl(0xb1bd20); }
    [Rva(0xb1afb0)] public void ClearAllBlockees(IBlocker blocker) { for(int i=m_blockedEnemyMgr.m_blockedEnemies.Count-1;i>=0;--i)m_blockedEnemyMgr.m_blockedEnemies[i].UnregisterBlocker(blocker);m_blockedEnemyMgr.m_totalVolume=0;m_blockedEnemyMgr.m_blockedEnemies.Clear();blocker.OnBlockeeChanged(); }
    [Rva(0xb1b1b0)] public bool HookBlockRadius(IBlocker blocker) { return m_blockRadiusMgr.HookBlockRadius(blocker); }
    [Rva(0xb1b190)] public float GetBlockRadius(IBlocker blocker) { return m_blockRadiusMgr.GetBlockRadius(blocker); }
    [Rva(0xb1b0f0)] public Torappu.Battle.TPhysic2D.TCircle GetBlockCircle(IBlocker blocker) { throw new NoImpl(0xb1b0f0); }
    [Rva(0xb1af60)] public bool CheckBlockVolumeNotExceeded(Enemy enemy, int maxVolume) { throw new NoImpl(0xb1af60); }
    [Rva(0xb1b1d0)] public void RecalculateBlockeesTotalVolume() { throw new NoImpl(0xb1b1d0); }
    [Rva(0xb1ba30)] public bool TryGetCombatTarget(out Enemy target) { target=null;var list=m_blockedEnemyMgr.m_blockedEnemies;for(int i=0;i<list.Count;++i){var e=list[i];if(e.alive && !e.isInvincible){target=e;return true;}}return false; }
    [Rva(0xb1ba10)] public void Tick(FP deltaTime) { if(m_findBlockeeTicker.m_tickCount>0) --m_findBlockeeTicker.m_tickCount; }
    [Rva(0xb1b2b0)] public void Reset() { m_findBlockeeTicker.Reset(false); var mgr=m_blockedEnemyMgr; mgr.m_totalVolume = 0; mgr.m_blockedEnemies.Clear(); }
    [Rva(0xb1c1a0)] public BlockManager() { m_blockRadiusMgr=new BlockRadiusManager();m_blockedEnemyMgr=new BlockedEnemyManager();m_findBlockeeTicker=new PeriodicTicker(3,false); }
}
