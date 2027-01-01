using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DynamicBuffTile : BuffTile
{
    public int _modeIndex;
    public TileBuffsAndEffectsPair[] _dynamicBuffs;
    public bool _dontClearEffectOnCharacterEnter;
    public bool _applyToEnemyWhenSwitchMode;
    public bool _updateEffectOnCharacterLeave;
    public bool _isObstacleLike;
    public TilePathCostCategory _pathCostCategory;
    public List<uint> m_charDynamicBuffUids;
    public Dictionary<ObjectPtr<Entity>, List<uint>> m_enemyDynamicBuffUids;
    public int m_cachedOriginMode;
    public List<Torappu.Battle.Effects.Effect> m_currentTileEffects;

    public virtual int modeIndex
    {
        [Rva(0x9040e0)] get { return _modeIndex; }
    }
    public override bool traceBuffUids
    {
        [Rva(0x5477a0)] get { return true; }
    }
    public BuffData[] dynamicBuffs
    {
        [Rva(0x907260)] get { return _modeIndex<CollectionExtensions.SafeCount(_dynamicBuffs)?_dynamicBuffs[_modeIndex].buffs:null; }
    }
    public string[] dynamicBuffEffects
    {
        [Rva(0x9071d0)] get { return _modeIndex<CollectionExtensions.SafeCount(_dynamicBuffs)?_dynamicBuffs[_modeIndex].effects:null; }
    }
    public override TilePathCostCategory pathCostCategory
    {
        [Rva(0x9072f0)] get { return _pathCostCategory; }
    }
    [Rva(0x9058e0)] public override void PreprocessTileOptions(ref Options tileOptions) { throw new NoImpl(0x9058e0); }
    [Rva(0x905f50)] public override void Init(TileData tileData, GridPosition pos) { throw new NoImpl(0x905f50); }
    [Rva(0x906810)] public bool SwitchMode(Func<int, int> modifyIndexFunc) { return SwitchMode(modifyIndexFunc(_modeIndex)); }
    [Rva(0x906880)] public virtual bool SwitchMode(int modeIndex) { throw new NoImpl(0x906880); }
    [Rva(0x906760)] public void ResetMode() { SwitchMode(_ResetMode_b__26_0(_modeIndex)); }
    [Rva(0x527f60)] public virtual void OnSwitchMode(int mode) { }
    [Rva(0x906db0)] public virtual void _UpdateEffects() { _ClearEffects();var list=dynamicBuffEffects;for(int i=0;i<CollectionExtensions.SafeCount(list);i++){if(string.IsNullOrEmpty(list[i]))continue;var effect=BattleController.instance.CreateEffect(list[i],effectHolder,null,true,1f);HandleMapEffect(effect);if(effect!=null)m_currentTileEffects.Add(effect);} }
    [Rva(0x906cc0)] public void _ClearEffects() { for(int i=0;i<CollectionExtensions.SafeCount(m_currentTileEffects);i++)m_currentTileEffects[i].FinishMe(false);m_currentTileEffects.Clear(); }
    [Rva(0x906be0)] public void _ApplyDynamicBuffs(Entity target, List<uint> buffUids) { if(CheckTargetInBlackList(target))return;ClearBuffs(target,buffUids);if(CollectionExtensions.SafeCount(dynamicBuffs)>0)target.AddBuffsToIdList(buffUids,dynamicBuffs,target,null,blackboard,null,null); }
    [Rva(0x9061f0)] public override void OnCharacterEnter(Character newChar, Character oldChar) { base.OnCharacterEnter(newChar,oldChar);ClearBuffs(oldChar,m_charDynamicBuffUids);if(_targetOptions.VerifyTarget(newChar,false))_ApplyDynamicBuffs(newChar,m_charDynamicBuffUids);if(!_dontClearEffectOnCharacterEnter)_ClearEffects(); }
    [Rva(0x906330)] public override void OnCharacterLeave(Character character) { base.OnCharacterLeave(character);ClearBuffs(character,m_charDynamicBuffUids);if(_updateEffectOnCharacterLeave)_UpdateEffects(); }
    [Rva(0x906580)] public override void OnRallyPointLikeReborn(Unit unit) { throw new NoImpl(0x906580); }
    [Rva(0x9064d0)] public override void OnRallyPointLikeFakeDeath(Unit unit) { throw new NoImpl(0x9064d0); }
    [Rva(0x906410)] public override void OnEnemyEnter(Enemy enemy) { base.OnEnemyEnter(enemy);if(_targetOptions.VerifyTarget(enemy,false))_ApplyDynamicBuffs(enemy,EnsureEnemyBuffList(enemy,m_enemyDynamicBuffUids)); }
    [Rva(0x906480)] public override void OnEnemyLeave(Enemy enemy) { base.OnEnemyLeave(enemy);ClearBuffs(enemy,EnsureEnemyBuffList(enemy,m_enemyDynamicBuffUids)); }
    [Rva(0x905e20)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x905e20); }
    [Rva(0x9066b0)] public override void PreloadBuffAssets() { throw new NoImpl(0x9066b0); }
    [Rva(0x907090)] public DynamicBuffTile() { throw new NoImpl(0x907090); }
    [Rva(0x906bd0)] public int _ResetMode_b__26_0(int mode) { return m_cachedOriginMode; }

    public partial struct TileBuffsAndEffectsPair
    {
        public BuffData[] buffs;
        public string[] effects;

    }
}
