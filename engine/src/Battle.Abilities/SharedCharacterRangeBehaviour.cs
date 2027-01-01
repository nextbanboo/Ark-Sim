using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class SharedCharacterRangeBehaviour : AbilityStandard.Behaviour, BattleAttackRangeController.IRangeListener
{
    public TargetValidator _validator;
    public TargetValidator _containsCharacterValidator;
    public PhysicsRange _targetRange;
    public bool _includeSelf;
    public bool _onlyIncludeSelf;
    public bool _updateOriginTile;
    public bool _bindOnAttach;
    public bool _clearCollidersOnDetach;
    public RangeData m_rangeData;
    public List<Tile> m_tmpTiles;
    public RangeExternColliderBatch m_externColliders;

    [Rva(0x10a5bf0)] public override void Init(AbilityStandard ability) { base.Init(ability); m_tmpTiles.Clear(); m_externColliders.Forget(); }
    [Rva(0x10a6040)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);_validator.SetData(owner,blackboard,false);if(_containsCharacterValidator!=null)_containsCharacterValidator.SetData(owner,blackboard,false);if(!_bindOnAttach)_DoBind(); }
    [Rva(0x10a5e10)] public override void OnEvent(AbilityStandard.Event ev) {
        base.OnEvent(ev);
        if (ev == AbilityStandard.Event.ON_ATTACHED && _bindOnAttach)
        {
            BattleController.instance.attackRangeController.AddRangeListener(this);
            _Refresh(BattleController.instance.attackRangeController.attackRangeTiles);
        }
        else if (ev == AbilityStandard.Event.ON_DETACHED)
        {
            if (_clearCollidersOnDetach)
            {
                m_externColliders.m_pendingDestroy.AddRange(m_externColliders.m_active);
                m_externColliders.m_active.Clear();
            }
            m_externColliders.DestroyPending(true);
            if (_bindOnAttach) BattleController.instance.attackRangeController.RemoveRangeListener(this);
        }
    }
    [Rva(0x10a6160)] public bool _CheckCharacter(TargetValidator validator, Character character) { if(character==null || !character.inited || character.isDummy)return false;if(!_includeSelf && character==owner)return false;if(_onlyIncludeSelf && character!=owner)return false;return validator.Validate(character); }
    [Rva(0x10a6560)] public bool _NeedUpdateByCharacter(Character character) { throw new NoImpl(0x10a6560); }
    [Rva(0x10a64a0)] public bool _NeedContainsCharacterAttackRange(Character character) { return _CheckCharacter(_containsCharacterValidator!=null?_containsCharacterValidator:_validator,character); }
    [Rva(0x10a67b0)] public void _UpdateRangeCollider() { throw new NoImpl(0x10a67b0); }
    [Rva(0x10a6920)] public void _UpdateRangeData(Dictionary<Character, List<Tile>> allRangeTiles)
    {
        m_tmpTiles.Clear();
        if (_updateOriginTile)
        {
            foreach (var pair in allRangeTiles)
                if (pair.Key.alive && _NeedContainsCharacterAttackRange(pair.Key))
                    m_tmpTiles.AddRange(pair.Key.originAttackRangeTiles);
        }
        else
        {
            foreach (var pair in allRangeTiles)
                if (_NeedContainsCharacterAttackRange(pair.Key)) m_tmpTiles.AddRange(pair.Value);
        }
        CollectionExtensions.RemoveDuplicationsInplace(m_tmpTiles);
        m_rangeData.direction = owner.direction;
        m_rangeData.grids.Clear();
        foreach (var tile in m_tmpTiles)
            m_rangeData.grids.Add(tile.gridPosition - owner.gridPosition);
        m_rangeData.OnInit();
        m_tmpTiles.Clear();
    }
    [Rva(0x10a65e0)] public void _Refresh(Dictionary<Character, List<Tile>> allRangeTiles) { _UpdateRangeData(allRangeTiles);m_externColliders.Rebuild(gameObject,m_rangeData,_targetRange);if(owner!=null)owner.OnAttackRangeChanged();BattleController.StartBattleCoroutine(owner,m_externColliders.DestroyPendingNextFixedUpdate()); }
    [Rva(0x10a62f0)] public void _DoBind() { throw new NoImpl(0x10a62f0); }
    [Rva(0x10a5cb0)] public void OnCharacterAttackRangeUpdate(Character character, Dictionary<Character, List<Tile>> allRangeTiles) { if (owner.isValid && owner.alive && _CheckCharacter(_validator, character)) _Refresh(allRangeTiles); }
    [Rva(0x10a6f90)] public SharedCharacterRangeBehaviour() { throw new NoImpl(0x10a6f90); }
}
