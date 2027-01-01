using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BuffTile : Tile, IBuffSource
{
    public static List<uint> EMPTY_IDS;
    public TargetOptions _targetOptions;
    public SideType _sourceSide;
    public BuffData[] _buffs;
    public bool _clearBuffsWhenLeft;
    public List<uint> m_charBuffUids;
    public Dictionary<ObjectPtr<Entity>, List<uint>> m_enemyBuffUids;

    public virtual bool traceBuffUids
    {
        [Rva(0x902410)] get { return _clearBuffsWhenLeft; }
    }
    public SideType sourceSide
    {
        [Rva(0x9023a0)] get { return _sourceSide; }
    }
    [Rva(0x901710)] public override void Init(TileData tileData, GridPosition pos) { base.Init(tileData,pos);_targetOptions.Init(_sourceSide,playerSideMask,null,MapLayer.DEFAULT);if(traceBuffUids)m_enemyBuffUids=new Dictionary<ObjectPtr<Entity>,List<uint>>();PreloadBuffAssets(); }
    [Rva(0x901660)] public virtual void GatherBuffs(List<BuffData> results) { results.AddRange(_buffs); }
    [Rva(0x9018a0)] public override void OnCharacterEnter(Character newChar, Character oldChar) { base.OnCharacterEnter(newChar,oldChar);ClearBuffs(oldChar,m_charBuffUids);if(_targetOptions.VerifyTarget(newChar,false))ApplyBuffs(newChar,m_charBuffUids); }
    [Rva(0x901990)] public override void OnCharacterLeave(Character character) { base.OnCharacterLeave(character);ClearBuffs(character,m_charBuffUids); }
    [Rva(0x901e10)] public override void OnRallyPointLikeReborn(Unit unit) { if(_targetOptions.VerifyTarget(unit,false))ApplyBuffs(unit,m_charBuffUids); }
    [Rva(0x901f00)] public override void OnTokenCategoryChanged(Token token) { if(_targetOptions.VerifyTarget(token,false))ApplyBuffs(token,m_charBuffUids); }
    [Rva(0x901a30)] public override void OnEnemyEnter(Enemy enemy) { base.OnEnemyEnter(enemy);if(enemy==null||!enemy.alive)return;if(_targetOptions.VerifyTarget(enemy,false))OnEnemyValid(enemy);else OnInvalidEnemyEnter(enemy); }
    [Rva(0x901c20)] public override void OnEnemyLeave(Enemy enemy) { base.OnEnemyLeave(enemy);OnEnemyInvalid(enemy); }
    [Rva(0x900f40)] public void ApplyBuffs(Entity target, List<uint> buffUids) { if(CheckTargetInBlackList(target))return;ClearBuffs(target,buffUids);if(_clearBuffsWhenLeft){target.AddBuffsToIdList(buffUids,_buffs,target,null,blackboard,null,null);return;}for(int i=0;i<_buffs.Length;i++)target.AddBuff(_buffs[i],target,null,blackboard,null,null,null); }
    [Rva(0x901320)] public void ClearBuffs(Entity target, List<uint> buffUids) { if(!traceBuffUids)return;if(target!=null)target.RemoveBuffs(buffUids);buffUids.Clear(); }
    [Rva(0x901450)] public List<uint> EnsureEnemyBuffList(Entity enemy, Dictionary<ObjectPtr<Entity>, List<uint>> buffUidDict) { if(!traceBuffUids||buffUidDict==null){EMPTY_IDS.Clear();return EMPTY_IDS;}var key=new ObjectPtr<Entity>(enemy);if(!buffUidDict.TryGetValue(key,out var list)){list=new List<uint>();buffUidDict.Add(key,list);}return list; }
    [Rva(0x901ff0)] public virtual void PreloadBuffAssets() { throw new NoImpl(0x901ff0); }
    [Rva(0x901d90)] public virtual void OnInvalidEnemyEnter(Enemy enemy) { }
    [Rva(0x901ce0)] public virtual void OnEnemyValid(Enemy enemy) { ApplyBuffs(enemy,EnsureEnemyBuffList(enemy,m_enemyBuffUids)); }
    [Rva(0x901b70)] public virtual void OnEnemyInvalid(Enemy enemy) { ClearBuffs(enemy,EnsureEnemyBuffList(enemy,m_enemyBuffUids)); }
    [Rva(0x901110)] public bool CheckTargetInBlackList(Entity target) { return target is Token t&&t!=null&&t.tokenCanBeOverlapDontAddTileBuff; }
    [Rva(0x902280)] public BuffTile() { _sourceSide=SideType.ALLY;_buffs=new BuffData[0];_clearBuffsWhenLeft=true;m_charBuffUids=new List<uint>(); }
    static BuffTile() { } // .cctor 0x9021f0: static data is imported from original memory
}
