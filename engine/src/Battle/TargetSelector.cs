using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class TargetSelector : MonoBehaviour, IDrawableRange
{
    public Func<Entity, bool> m_validator;
    public Func<Entity, bool> m_validateTargetFunc;
    public Func<Tile, bool> m_validateTileFunc;

    public Entity owner { get; set; }
    public Ability ability { get; set; }
    public virtual bool ignoreMapLayer
    {
        [Rva(0xa99280)] get { return false; }
    }
    public virtual bool ignoreHitRange
    {
        [Rva(0xa99220)] get { return false; }
    }
    public virtual bool forceIgnoreCamouflage
    {
        [Rva(0xa991c0)] get { return false; }
    }
    public virtual ActionPurposeMask sourcePurposeMask
    {
        [Rva(0xa920f0)] get { throw new NoImpl(0xa920f0); }
    }
    public Func<Entity, bool> validator
    {
        [Rva(0xa994e0)] get { return m_validator; }
    }
    public Func<Entity, bool> validateTargetFunc
    {
        [Rva(0xa99340)] get { return m_validateTargetFunc ??= ValidateTarget; }
    }
    public Func<Tile, bool> validateTileFunc
    {
        [Rva(0xa99410)] get { return m_validateTileFunc ??= ValidateTile; }
    }
    [Rva(0xa98640)] public virtual void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { this.owner=owner;this.ability=ability; m_validator=validator; }
    [Rva(0xa98400)] public ReusableList<Entity> FindTargets_DISPOSE(ILocatable locate) { return DoFindTargets_DISPOSE(locate.mapPosition); }
    [Rva(0xa98360)] public ReusableList<Entity> FindTargets_DISPOSE(Vector2 pos) { return DoFindTargets_DISPOSE(pos); }
    public abstract ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos);
    public abstract bool CheckTargetIn(ILocatable target);
    [Rva(0xa91ff0)] public virtual bool CheckTargetInOriginRange(ILocatable target) { throw new NoImpl(0xa91ff0); }
    [Rva(0xa98810)] public virtual bool ValidateTarget(Entity target) { var own=owner; bool can=forceIgnoreCamouflage || ability.canSelectCamouflageTarget; var purpose=sourcePurposeMask; bool layers=ignoreMapLayer, hits=ignoreHitRange; return ValidateTarget(target,own,can,purpose,layers,hits) && (m_validator==null || m_validator(target)); }
    [Rva(0xa98c90)] public static bool ValidateTarget(Entity target, Entity owner, bool canSelectCamouflageTarget, ActionPurposeMask purposeMask, bool ignoreMapLayer, bool ignoreHitRange) { if(!ignoreMapLayer && owner.mapLayer!=target.mapLayer) return false; if(!ignoreHitRange && !target.IsInHitRange(new Entity.HitRangeOption{pos=owner.gridPosition,sourceEntity=owner,purposeMask=purposeMask})) return false; if(!canSelectCamouflageTarget && target.isCamouflage && ((target.side & BattleUtil.ConvertSideType(owner.side,SideType.ENEMY)) == target.side))return false;return true; }
    [Rva(0xa98f00)] public virtual bool ValidateTile(Tile tile) { return true; }
    [Rva(0xa99010)] public virtual bool VerifyTarget(List<Entity> candidates) { throw new NoImpl(0xa99010); }
    [Rva(0xa98f70)] public virtual bool VerifyTarget(Entity candidate) { throw new NoImpl(0xa98f70); }
    public abstract List<Tile> FindTiles(Vector2 pos);
    [Rva(0xa83070)] public virtual List<Projectile> FindProjectiles_CLEAR(Vector2 pos) { return null; }
    [Rva(0xa98740)] public virtual void SetData(Blackboard blackboard) { var current=ability; ability=current; }
    [Rva(0xa985e0)] public virtual void OnCastedOnTarget(Entity target) { }
    [Rva(0xa92080)] public virtual void OnAbilityExtendUpdated(FP extend) { }
    [Rva(0xa99100)] public TargetSelector() { throw new NoImpl(0xa99100); }
}
