using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class Leizi2Talent1Ability : AbstractBasicAttack, BattleAttackRangeController.IRangeListener
{
    public List<string> _projectileKeyList;
    public string _maxCountKey;
    public int _maxCount;
    public string _maxCountKeySpecial;
    public string _useSpecialMaxCountKey;
    public int _maxCountSpecial;
    public List<int> _resetCountList;
    public List<int> _resetCountListSpecial;
    public string _useSpecialResetListKey;
    public string _intervalKey;
    public float _interval;
    public float _rangeCastDelay;
    public float _tileCastDelay;
    public DamageType _damageType;
    public DamageType _extraDamageType;
    public string _forceBuffMarkKey;
    public string _projectileIndexKey;
    public BuffData[] _passiveBuffsToOwner;
    public BuffData[] _buffsToOwnerOnCast;
    public int m_maxCount;
    public int m_maxCountSpecial;
    public float m_interval;
    public Dictionary<GridPosition, int> m_tileCountMap;
    public List<GridPosition> m_curAttackRange;
    public Dictionary<int, HashSet<GridPosition>> m_distanceMap;
    public PeriodicTimer m_intervalTicker;
    public const string CUSTOM_MODIFIER_KEY = "leizi2";

    public override DamageType damageType
    {
        [Rva(0xfa7aa0)] get { return _damageType; }
    }
    public override DamageType extraDamageType
    {
        [Rva(0xfa7b00)] get { return _extraDamageType; }
    }
    [Rva(0xfa6250)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0xfa6250); }
    [Rva(0xfa63f0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { if((int)ev!=0)return null;PreprocessActionsForProjectile(m_actions);return m_actions; }
    [Rva(0xfa61b0)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xfa61b0); }
    [Rva(0xfa69d0)] public override void OnTick(FP deltaTime) {
        base.OnTick(deltaTime);
        if (m_intervalTicker.isValid && m_intervalTicker.Update(deltaTime))
        {
            m_intervalTicker.Reset((FP)m_interval, true);
            _OnPassivelyCast();
        }
    }
    [Rva(0xfa6320)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfa6390)] public override IList<BuffData> GetPassiveBuffs() { return _passiveBuffsToOwner; }
    [Rva(0xfa64c0)] public override Torappu.Battle.Action.Nodes.ApplyDamage NewDamageNode(DamageType type, FP scale) { return new Torappu.Battle.Action.Nodes.ApplyDamage(type,applyWay,scale,attackType,useDynamicAttackType,"leizi2"); }
    [Rva(0xfa6050)] public override void DoSetData(Entity entity, Options ops) { base.DoSetData(entity,ops);m_maxCount=blackboard.GetIntOrDefault(_maxCountKey,_maxCount,true);m_maxCountSpecial=blackboard.GetIntOrDefault(_maxCountKeySpecial,_maxCountSpecial,true);m_interval=blackboard.GetFloatOrDefault(_intervalKey,_interval,true); }
    [Rva(0xfa5dd0)] public override void DoAttach(Entity entity) {
        base.DoAttach(entity);
        m_intervalTicker.Reset((FP)m_interval, true);
        BattleController.instance.attackRangeController.AddRangeListener(this);
    }
    [Rva(0xfa5ef0)] public override void DoDetach() { { base.DoDetach(); BattleController.instance.attackRangeController.RemoveRangeListener(this); BattleController.StopAllBattleCoroutines(this, true); m_tileCountMap.Clear(); m_curAttackRange.Clear(); } }
    [Rva(0xfa6b20)] public override void Reset() {
        base.Reset();
        m_tileCountMap.Clear();
    }
    [Rva(0xfa6630)] public void OnCharacterAttackRangeUpdate(Character character, Dictionary<Character, List<Tile>> allRangeTiles) {
        var self = m_owner.Lock() as Character;
        if (character == null || self == null || character != self) return;
        m_curAttackRange.Clear();
        m_curAttackRange.AddRange(allRangeTiles[self].ConvertAll(__c.__9__42_0 ??= new Converter<Tile, GridPosition>(__c.__9._OnCharacterAttackRangeUpdate_b__42_0)));
    }
    [Rva(0xfa5860)] public void CastToAttackRangeTiles(int times, float specialRangeCastDelay) { _CalculateManhattanDistance(m_curAttackRange);BattleController.StartBattleCoroutine(this,new __DoCastOnAttackRangeTiles_d__49(0){__4__this=this,times=times,specialRangeCastDelay=specialRangeCastDelay}); }
    [Rva(0xfa59e0)] public void CastToTile(int projectileIndex, Tile tile, bool force) {
        if (projectileIndex >= _projectileKeyList.Count || string.IsNullOrEmpty(_projectileKeyList[projectileIndex])) return;
        var projectile = BattleController.instance.CreateProjectile(_projectileKeyList[projectileIndex], owner, owner.muzzleMountPoint, tile, this, out _);
        if (force && !string.IsNullOrEmpty(_forceBuffMarkKey))
        {
            projectile.RegisterExtraBlackboard(blackboard, true);
            projectile.blackboard.Assign(_forceBuffMarkKey, 1f);
        }
        foreach (var data in _buffsToOwnerOnCast)
            owner.AddBuff(data, owner, this, new Blackboard(blackboard), null, null, null);
    }
    [Rva(0xfa5cd0)] public void CastToTile(Tile tile, bool force) { throw new NoImpl(0xfa5cd0); }
    [Rva(0xfa6960)] public void OnDestroy() { throw new NoImpl(0xfa6960); }
    [Rva(0xfa7170)] public void _OnPassivelyCast()
    {
        int max = blackboard.GetBoolOrDefault(_useSpecialMaxCountKey, false, true) ? _maxCountSpecial : _maxCount;
        foreach (var grid in m_curAttackRange)
        {
            if (!m_tileCountMap.ContainsKey(grid))
            {
                m_tileCountMap.Add(grid, BattleController.randomImp.Range(0, max));
                continue;
            }
            m_tileCountMap[grid]++;
            if (m_tileCountMap[grid] < max) continue;
            if (string.IsNullOrEmpty(_useSpecialResetListKey))
            {
                Debug.LogError("Leizi2Talent1Ability: _useSpecialResetListKey is empty");
                return;
            }
            var resetList = blackboard.GetBoolOrDefault(_useSpecialResetListKey, false, true)
                ? _resetCountListSpecial : _resetCountList;
            int resetIndex = BattleController.randomImp.Range(0, resetList.Count);
            if (resetIndex >= resetList.Count)
            {
                Debug.LogError(string.Format("Leizi2Talent1Ability: resetIndex out of range, resetIndex: {0}, resetList.Count: {1}", resetIndex, resetList.Count));
                return;
            }
            m_tileCountMap[grid] = resetList[resetIndex];
            var tile = Map.instance.GetTile(grid);
            if (tile == null) continue;
            int projectileIndex = string.IsNullOrEmpty(_projectileIndexKey) ? 0 : blackboard.GetIntOrDefault(_projectileIndexKey, 0, true);
            CastToTile(projectileIndex, tile, false);
        }
    }
    [Rva(0xfa6bc0)] public void _CalculateManhattanDistance(List<GridPosition> list) {
        m_distanceMap.Clear();
        var origin = owner.gridPosition;
        foreach (var pos in list)
        {
            int distance = Math.Abs(origin.row - pos.row) + Math.Abs(origin.col - pos.col);
            if (m_distanceMap.TryGetValue(distance, out var group)) group.Add(pos);
            else m_distanceMap.Add(distance, new HashSet<GridPosition> { pos });
        }
    }
    [Rva(0xfa6f90)] public IEnumerator _DoCastOnAttackRangeTiles(int times, float specialRangeCastDelay) { throw new NoImpl(0xfa6f90); }
    [Rva(0xfa7070)] public IEnumerator _DoCastOnTile(int times, int projectileIndex, Tile tile) { return new __DoCastOnTile_d__50(0){__4__this=this,times=times,projectileIndex=projectileIndex,tile=tile}; }
    [Rva(0xfa6f00)] public void _ClearCoroutine() { throw new NoImpl(0xfa6f00); }
    [Rva(0xfa76f0)] public Leizi2Talent1Ability() { throw new NoImpl(0xfa76f0); }

    public sealed partial class __c
    {
        public static __c __9;
        public static Converter<Tile, GridPosition> __9__42_0;

        static __c() { } // .cctor 0xfb5f40: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0xfb5d60)] public GridPosition _OnCharacterAttackRangeUpdate_b__42_0(Tile tile) { return tile.gridPosition; }
    }

    public sealed partial class __DoCastOnAttackRangeTiles_d__49 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Leizi2Talent1Ability __4__this;
        public int times;
        public float specialRangeCastDelay;
        public float _delay_5__2;
        public int _projectileIndex_5__3;
        public int _distance_5__4;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoCastOnAttackRangeTiles_d__49(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xfb5fc0)] public bool MoveNext() {
        var ability = __4__this;
        if (__1__state == 0)
        {
            __1__state = -1;
            _delay_5__2 = 0f;
            _projectileIndex_5__3 = 0;
            if (!string.IsNullOrEmpty(ability._projectileIndexKey))
                _projectileIndex_5__3 = ability.blackboard.GetIntOrDefault(ability._projectileIndexKey, 0, true);
            _distance_5__4 = 0;
        }
        else if (__1__state == 1)
        {
            __1__state = -1;
            _delay_5__2 += specialRangeCastDelay >= 0f ? specialRangeCastDelay : ability._rangeCastDelay;
            _distance_5__4++;
        }
        else return false;
        if (_distance_5__4 >= ability.m_distanceMap.Count) return false;
        if (ability.m_distanceMap.TryGetValue(_distance_5__4, out var positions))
            foreach (var pos in positions)
            {
                var tile = Map.instance.GetTile(pos);
                if (tile != null)
                    BattleController.StartBattleCoroutine(ability, ability._DoCastOnTile(times, _projectileIndex_5__3, tile));
            }
        __2__current = AsyncUtil.WaitForFixedSeconds(_delay_5__2);
        __1__state = 1;
        return true;
    }
        [Rva(0xfb6320)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoCastOnAttackRangeTiles_d__49() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class __DoCastOnTile_d__50 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Tile tile;
        public Leizi2Talent1Ability __4__this;
        public int projectileIndex;
        public int times;
        public int _i_5__2;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoCastOnTile_d__50(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xfb6370)] public bool MoveNext() {
        if (__1__state == 0) _i_5__2 = 0;
        else if (__1__state == 1) _i_5__2++;
        else return false;
        __1__state = -1;
        if (_i_5__2 >= times) return false;
        if (tile.heightType == 0) __4__this.CastToTile(projectileIndex, tile, true);
        __2__current = AsyncUtil.WaitForFixedSeconds(__4__this._tileCastDelay);
        __1__state = 1;
        return true;
    }
        [Rva(0xfb6420)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoCastOnTile_d__50() { } // Placeholder: for subclasses and for loading snapshots
    }
}
