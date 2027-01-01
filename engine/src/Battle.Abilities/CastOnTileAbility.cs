using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public abstract partial class CastOnTileAbility : AbstractAnimatedAbility
{
    public string _tileEffect;
    public bool _tileHoldEffect;
    public string _startEffect;
    public List<string> _extraStartEffects;
    public bool _faceToTile;
    public bool _finishStartEffectsOnCastOnTile;
    public bool _castTileEffectsOnCastStart;
    public bool _finishTileEffectsOnCastOnTile;
    public bool _finishTileEffectsOnCastEnd;
    public bool _finishTileStartEffectWhenCast;
    public bool _finishStartEffectsOnDetached;
    public bool _finishTileEffectsOnDetached;
    public bool _useDynamicAttackType;
    public bool _alwaysIncludeInputTargetRootTile;
    public bool _useOwnerRootTileAsTargetSource;
    public List<Tile> m_castTiles;
    public ListDict<ObjectPtr<Torappu.Battle.Effects.Effect>, Tile> m_startEffect;
    public ListDict<ObjectPtr<Torappu.Battle.Effects.Effect>, Tile> m_tileEffects;

    public bool isSelectTargetFromOwner
    {
        [Rva(0xfa30a0)] get { throw new NoImpl(0xfa30a0); }
    }
    public bool needExtraStartEffects
    {
        [Rva(0xfa3120)] get { throw new NoImpl(0xfa3120); }
    }
    public override bool useDynamicAttackType
    {
        [Rva(0xfa3210)] get { return _useDynamicAttackType; }
    }
    public virtual bool alwaysIncludeInputTargetRootTile
    {
        [Rva(0xfa2fe0)] get { return _alwaysIncludeInputTargetRootTile; }
    }
    public virtual bool finishStartEffectsOnCastEnd
    {
        [Rva(0xfa3040)] get { return _finishStartEffectsOnCastOnTile; }
    }
    public bool needTrackTileEffects
    {
        [Rva(0xfa3190)] get { throw new NoImpl(0xfa3190); }
    }
    [Rva(0xfa1230)] public override void DealWithFaceDirection() { base.DealWithFaceDirection();if(_faceToTile && m_castTiles.Count>0)owner.FaceToTarget(m_castTiles[0].mapPosition,forceFaceToDirection,false); }
    [Rva(0xfa0ff0)] public override bool CheckDownAttack() { throw new NoImpl(0xfa0ff0); }
    [Rva(0xfa10c0)] public override bool CheckUpAttack() { throw new NoImpl(0xfa10c0); }
    [Rva(0xfa17b0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xfa1190)] public override void CleanupForNextCast()
    {
        base.CleanupForNextCast();
        m_castTiles.Clear();
    }
    [Rva(0xfa1b10)] public override void OnCastStart() { base.OnCastStart();if(!string.IsNullOrEmpty(_startEffect)){for(int i=0;i<m_castTiles.Count;i++){var fx=BattleController.instance.CreateEffect(_startEffect,m_castTiles[i],owner,1f);m_startEffect[fx]=m_castTiles[i];if(_extraStartEffects!=null)for(int j=0;j<_extraStartEffects.Count;j++){fx=BattleController.instance.CreateEffect(_extraStartEffects[j],m_castTiles[i],owner,1f);m_startEffect[fx]=m_castTiles[i];}}}if(_castTileEffectsOnCastStart)for(int i=0;i<m_castTiles.Count;i++)_CreateTileEffect(m_castTiles[i]); }
    [Rva(0xfa1a60)] public virtual void OnCastOnTile(Tile tile, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { if(!_castTileEffectsOnCastStart)_CreateTileEffect(tile); }
    [Rva(0xfa28b0)] public void _CreateTileEffect(Tile tile) { if(string.IsNullOrEmpty(_tileEffect))return;var fx=BattleController.instance.CreateEffect(_tileEffect,tile,owner,playbackSpeed);if(_finishTileEffectsOnCastOnTile||_finishTileEffectsOnCastEnd||_finishTileEffectsOnDetached)m_tileEffects[fx]=tile;if(_tileHoldEffect)tile.HoldEffect(_tileEffect,fx); }
    [Rva(0xfa1670)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xfa1670); }
    [Rva(0xfa1350)] public sealed override bool DoCastOnTargets(IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { bool any=false;for(int i=0;i<m_castTiles.Count;i++){var tile=m_castTiles[i];any=true;OnCastOnTile(tile,actions,buffs,attachments);if(_finishTileStartEffectWhenCast)_FinishTileStartEffect(tile);if(CheckFinished())break;}if(_finishStartEffectsOnCastOnTile && m_startEffect.Count>0){for(int i=0;i<m_startEffect.Count;i++)if(m_startEffect[i].Key.isValid)m_startEffect[i].Key.Lock().FinishMe(false);m_startEffect.Clear();}if(_finishTileEffectsOnCastOnTile)_FinishTileEffects();return any; }
    [Rva(0xfa2aa0)] public void _FinishTileEffects() { throw new NoImpl(0xfa2aa0); }
    [Rva(0xfa2c70)] public void _FinishTileStartEffect(Tile target) { throw new NoImpl(0xfa2c70); }
    [Rva(0xfa1840)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason);if(_finishTileEffectsOnCastEnd||_finishTileEffectsOnCastOnTile)_FinishTileEffects();if(finishStartEffectsOnCastEnd && m_startEffect.Count>0){for(int i=0;i<m_startEffect.Count;i++)if(m_startEffect[i].Key.isValid)m_startEffect[i].Key.Lock().FinishMe(false);m_startEffect.Clear();} }
    [Rva(0xfa1f10)] public override void OnDetached() { if(_finishStartEffectsOnDetached && m_startEffect.Count>0){for(int i=0;i<m_startEffect.Count;i++)if(m_startEffect[i].Key.isValid)m_startEffect[i].Key.Lock().FinishMe(false);m_startEffect.Clear();}if(_finishTileEffectsOnDetached)_FinishTileEffects();m_tileEffects.Clear();base.OnDetached(); }
    [Rva(0xfa2140)] public override void Reset()
    {
        base.Reset();
        m_tileEffects.Clear();
    }
    [Rva(0xfa2210)] public sealed override bool UpdateTargets(bool updateInputPos)
    {
        var target = m_inputTarget.Value.Lock();
        if (updateInputPos && target != null)
            m_inputTarget = new KeyValuePair<Vector2, ObjectPtr<Entity>>(target.mapPosition, m_inputTarget.Value);
        var pos = m_inputTarget.Key;
        m_castTiles.Clear();
        List<Tile> tiles = null;
        switch (selectTargetSource)
        {
            case SelectTargetSource.NONE:
                return true;
            case SelectTargetSource.FROM_OWNER:
                if (selector != null && m_owner.isValid)
                {
                    var from = _useOwnerRootTileAsTargetSource ? m_owner.Lock().rootTile.mapPosition : m_owner.Lock().mapPosition;
                    tiles = selector.FindTiles(from);
                }
                break;
            case SelectTargetSource.INPUT_TARGET:
                if (selector != null && target != null) tiles = selector.FindTiles(target.mapPosition);
                break;
            case SelectTargetSource.INPUT_POINT:
                if (selector != null) tiles = selector.FindTiles(pos);
                break;
            case SelectTargetSource.INPUT_GRID_POS:
                if (selector != null) tiles = selector.FindTiles(GridPosition.FromVectorPosition(pos).asLocalPosition);
                break;
        }
        if (tiles != null) m_castTiles.AddRange(tiles);
        if (_alwaysIncludeInputTargetRootTile && target != null && !m_castTiles.Contains(target.rootTile))
        {
            if (m_castTiles.Count > 0) m_castTiles.RemoveAt(m_castTiles.Count - 1);
            m_castTiles.Add(target.rootTile);
        }
        return allowNoTarget || m_castTiles.Count > 0;
    }
    [Rva(0xfa2e90)] public CastOnTileAbility() { throw new NoImpl(0xfa2e90); }
}
