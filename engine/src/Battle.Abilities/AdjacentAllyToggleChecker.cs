using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Torappu.Battle.Action;

namespace Torappu.Battle.Abilities;

public partial class AdjacentAllyToggleChecker : ToggleablePassiveBuffAbility.Checker
{
    public DistanceType _distanceType;
    public int _minManhattan;
    public int _maxManhattan;
    public int _minSquareDistance;
    public int _maxSquareDistance;
    public string _rangeId;
    public CheckType _checkType;
    public bool _needProfessionMask;
    public ProfessionCategory _professionMask;
    public bool _needBuildableType;
    public BuildableType _buildableType;
    public bool _forceCheckSide;
    public SideType _checkSide;
    public bool _reverseToggle;
    public List<string> _tags;

    [Rva(0xfe8270)] public override void LoadData(Blackboard blackboard) { }
    [Rva(0xfe82d0)] public override void OnAttached() { var ep=BattleController.instance.eventPool; ep.On((BattleEvent)5,_OnAdjacentChanged); ep.On((BattleEvent)28,_OnAdjacentChanged); ep.On((BattleEvent)6,_OnAdjacentChanged); }
    [Rva(0xfe84f0)] public override void OnDetached() { var ep=BattleController.instance.eventPool; ep.Remove((BattleEvent)5,_OnAdjacentChanged); ep.Remove((BattleEvent)28,_OnAdjacentChanged); ep.Remove((BattleEvent)6,_OnAdjacentChanged); }
    [Rva(0xfe8200)] public override bool CheckInitialToggled() { return _reverseToggle?!_CheckCondition():_CheckCondition(); }
    [Rva(0xfe90b0)] public void _OnAdjacentChanged(object arg)
    {
        var unit = arg as Unit;
        if (unit == null) return;
        if (unit.side != owner.side) { if (!_forceCheckSide) return; if (unit.side != _checkSide) return; }
        toggled = _reverseToggle ? !_CheckCondition() : _CheckCondition();
    }
    [Rva(0xfe8710)] public bool _CheckCondition()
    {
        var units = BattleController.instance.unitManager.GetUnitsBySingleSide(_forceCheckSide ? _checkSide : owner.side);
        if (_checkType == CheckType.AT_LEAST_ONE)
        {
            for (int i = 0; i < units.count; i++)
            {
                if (units[i] == owner || !units[i].alive) continue;
                if (_CheckDetail(units[i]) && _CheckDistance(units[i]) && _CheckTag(units[i])) return true;
            }
            return false;
        }
        if (_checkType != CheckType.ALL) return false;
        for (int i = 0; i < units.count; i++)
        {
            if (units[i] == owner || !units[i].alive) continue;
            if (_CheckDetail(units[i]) && !_CheckDistance(units[i])) return false;
        }
        return true;
    }
    [Rva(0xfe8f80)] public bool _CheckTag(Unit other) { for (int i = 0; i < _tags.Count; i++) if (!other.CheckHasFilterTag(_tags[i])) return false; return true; }
    [Rva(0xfe8a20)] public bool _CheckDetail(Unit other)
    {
        if (_needProfessionMask) { var c = other as Character; return c != null && BattleUtil.CheckProfessionMask(_professionMask, c.data.profession, false); }
        if (!_needBuildableType) return true;
        var ch = other as Character;
        return ch != null && (_buildableType & ch.buildCondition.buildableType) != 0;
    }
    [Rva(0xfe8bf0)] public bool _CheckDistance(Unit other)
    {
        if (_distanceType == DistanceType.MANHATTEN)
        {
            int d = (other.gridPosition - owner.gridPosition).manhattan;
            if (_minManhattan >= 0 && d < _minManhattan) return false;
            return _maxManhattan < 0 || d <= _maxManhattan;
        }
        if (_distanceType == DistanceType.SQUARE)
        {
            var g = other.gridPosition - owner.gridPosition;
            int d = Math.Max(Math.Abs(g.row), Math.Abs(g.col));
            if (_minSquareDistance >= 0 && d < _minSquareDistance) return false;
            return _maxSquareDistance < 0 || d <= _maxSquareDistance;
        }
        if (_distanceType != DistanceType.INRANGE || string.IsNullOrEmpty(_rangeId)) return false;
        return LitePhysicsUtil.CheckOverlapInBox(_rangeId, other, owner, owner.direction);
    }
    [Rva(0xfe9220)] public AdjacentAllyToggleChecker() { throw new NoImpl(0xfe9220); }

    public enum DistanceType { MANHATTEN = 0, SQUARE = 1, INRANGE = 2, }
    public enum CheckType { AT_LEAST_ONE = 0, ALL = 1, }
}
