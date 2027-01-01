using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Token : Character
{
    public SideType _sideType;
    public EntityCategory _category;
    public Deck.Card.CardPolicy _cardPolicy;
    public bool _alwaysShowHp;
    public bool _alwaysHideHp;
    public bool _alwaysHideSp;
    public bool _forceUseAllyHud;
    public bool _rewriteTileOptions;
    public bool _rewriteTileHeightTypeOnMode;
    public bool _rewriteTileHeightTypeOnModeBySelf;
    public bool _ignoreBlockAnyRoutes;
    public bool _setTileGraphicDirtyWhenSwitchMode;
    public bool _hideTileOptions;
    public bool _isInfinity;
    public bool _ignoreExcludeFromBattle;
    public bool _notShowInDeck;
    public bool _asRewardCardInLegionMode;
    public bool _rechargeOnlyOnce;
    public Ability _willBuildOverlapBuffSource;
    public bool _assignDirectionToBBWhenTryingOverlap;
    public bool _updateCardStateAfterOverlapLikeSpawn;
    public Deck.Card.State _newCardStateAfterOverlapLikeSpawn;
    public bool _tokenCanBeOverlapDontAddTileBuff;
    public EntityCategory m_category;

    public bool isEnemySideToken
    {
        [Rva(0xb31df0)] get { return _sideType == SideType.ENEMY; }
    }
    public override bool hideTileOption
    {
        [Rva(0xb31c70)] get { return _hideTileOptions; }
    }
    public override SideType initSideType
    {
        [Rva(0xb31d90)] get { return _sideType; }
    }
    public override EntityCategory category
    {
        [Rva(0xb2c5b0)] get { return m_category == EntityCategory.NONE ? _category : m_category; }
    }
    public Deck.Card.CardPolicy cardPolicy
    {
        [Rva(0xb31bb0)] get { return _cardPolicy; }
    }
    public bool isUnique
    {
        [Rva(0xb31eb0)] get { return _cardPolicy == Deck.Card.CardPolicy.UNIQUE; }
    }
    public override bool showHpSlider
    {
        [Rva(0xb32a50)] get { throw new NoImpl(0xb32a50); }
    }
    public override bool showSpSlider
    {
        [Rva(0xb32c10)] get { throw new NoImpl(0xb32c10); }
    }
    public bool rechargeOnlyOnce
    {
        [Rva(0xb32270)] get { return _rechargeOnlyOnce; }
    }
    public bool isInfinity
    {
        [Rva(0xb31e50)] get { return _isInfinity; }
    }
    public bool ignoreExcludeFromBattle
    {
        [Rva(0xb31d30)] get { return _ignoreExcludeFromBattle; }
    }
    public bool notShowInDeck
    {
        [Rva(0xb32210)] get { return _notShowInDeck; }
    }
    public bool asRewardCardInLegionMode
    {
        [Rva(0xb31af0)] get { return _asRewardCardInLegionMode; }
    }
    public bool alwaysShowHp
    {
        [Rva(0xb31a90)] get { return _alwaysShowHp; }
    }
    public bool alwaysHideHp
    {
        [Rva(0xb31930)] get { throw new NoImpl(0xb31930); }
    }
    public bool alwaysHideSp
    {
        [Rva(0xb319e0)] get { throw new NoImpl(0xb319e0); }
    }
    public override bool forceUseAllyHud
    {
        [Rva(0xb31c10)] get { return _forceUseAllyHud; }
    }
    public override bool allowWithdrawGainCost
    {
        [Rva(0xb318d0)] get { return false; }
    }
    public bool rewriteTileOptions
    {
        [Rva(0xb32990)] get { return _rewriteTileOptions; }
    }
    public bool rewriteTileHeightTypeOnMode
    {
        [Rva(0xb32630)] get { return _rewriteTileHeightTypeOnMode; }
    }
    public bool rewriteTileHeightTypeOnModeBySelf
    {
        [Rva(0xb325d0)] get { return _rewriteTileHeightTypeOnModeBySelf; }
    }
    public bool setTileGraphicDirtyWhenSwitchMode
    {
        [Rva(0xb329f0)] get { return _setTileGraphicDirtyWhenSwitchMode; }
    }
    public bool ignoreBlockAnyRoutes
    {
        [Rva(0xb31cd0)] get { return _ignoreBlockAnyRoutes; }
    }
    public bool tokenCanBeOverlapDontAddTileBuff
    {
        [Rva(0xb32f00)] get { return _tokenCanBeOverlapDontAddTileBuff; }
    }
    public Tile.Options tileOptions
    {
        [Rva(0xb32d10)] get { return ((currentMode != null ? currentMode : defaultMode) as TokenMode)._tileOptions; }
    }
    public bool keepCurrentPassableMask
    {
        [Rva(0xb32090)] get { var m = (currentMode != null ? currentMode : defaultMode) as TokenMode; return m != null && m._keepCurrentPassableMask; }
    }
    public bool keepCurrentBuildableType
    {
        [Rva(0xb31f10)] get { var m = (currentMode != null ? currentMode : defaultMode) as TokenMode; return m != null && m._keepCurrentBuildableType; }
    }
    public bool rewriteTileHeightType
    {
        [Rva(0xb32690)] get { var m = (currentMode != null ? currentMode : defaultMode) as TokenMode; return m != null && m._rewriteTileHeightType; }
    }
    public bool rewriteTileHeight
    {
        [Rva(0xb32810)] get { var m = (currentMode != null ? currentMode : defaultMode) as TokenMode; return m != null && m._rewriteTileHeight; }
    }
    public float rewriteHeight
    {
        [Rva(0xb322d0)] get { var m = (currentMode != null ? currentMode : defaultMode) as TokenMode; return m != null ? m._rewriteHeight : 0f; }
    }
    public bool rewriteTileAdvancedBuildMask
    {
        [Rva(0xb32450)] get { var m = (currentMode != null ? currentMode : defaultMode) as TokenMode; return m != null && m._rewriteTileAdvancedBuildMask; }
    }
    public override bool assignDirectionToBBWhenTryingOverlapCharacter
    {
        [Rva(0xb31b50)] get { return _assignDirectionToBBWhenTryingOverlap; }
    }
    [Rva(0xb2c4b0)] public override void OnBorn() { m_category = _category;
        var dir = SharedConsts.FOUR_WAYS[(int)direction];
        if (!isFixedRotation && (direction == SharedConsts.Direction.UP || direction == SharedConsts.Direction.DOWN) && Map.instance.TryGetInitialLOrR(gridPosition, out var lr))
        {
            var add = SharedConsts.FOUR_WAYS[(int)lr] * 0.5f;
            dir = new Vector2(add.x + dir.x, add.y + dir.y).normalized;
        }
        FaceTo(dir, true, false);
        base.OnBorn(); }
    [Rva(0xb2a690)] public override void OnReset() { base.OnReset();m_category=EntityCategory.NONE; }
    [Rva(0xb30fe0)] public override void OnSwitchMode(UnitMode next, UnitMode last, bool restartFSM) { base.OnSwitchMode(next,last,restartFSM);bool changed=!isDummy&&last!=null&&last!=next;if(_rewriteTileOptions&&changed){if(!_rewriteTileHeightTypeOnMode)rootTile.TryUpdateOptions(tileOptions,keepCurrentPassableMask,ignoreBlockAnyRoutes,keepCurrentBuildableType);else rootTile.RefreshOptionsOnly(rootTile.options,_rewriteTileHeightTypeOnModeBySelf?this:rootTile.GetCharacter() as Token);}if(changed&&currentMode is TokenMode mode&&mode._doCategoryChangedOperation)OnTokenCategoryChanged();if(_setTileGraphicDirtyWhenSwitchMode&&rootTile!=null){rootTile.RefreshExtraTileGraphic(true);Map.instance.SetBuildableDirty(true);} }
    [Rva(0xb309a0)] public override float GetTileLocateHeight() { float h = base.GetTileLocateHeight(); return _NeedReduceSelfLocatedHeight() ? h - rewriteHeight : h; }
    [Rva(0xb314f0)] public bool _NeedReduceSelfLocatedHeight() { return rewriteTileHeightType && rewriteTileHeight; }
    [Rva(0xb30bc0)] public override bool OnEntityOverlapLikeOperationSucceed(SharedConsts.Direction direction, Tile targetTile, Deck.SpawnDetailsTracker spawnDetailsTracker, bool assignDirectionToBB) { if (base.OnEntityOverlapLikeOperationSucceed(direction, targetTile, spawnDetailsTracker, assignDirectionToBB))
            return true;
        if (targetTile.GetCharacter() == null)
            return false;
        if (!buildCondition.CheckBuildable(targetTile, direction, true, overflowOccupiedCnt, data, BuildCondition.BuildConditionCheckParams.DEFAULT, playerSide, false))
            return false;
        var ability = _willBuildOverlapBuffSource;
        if (ability == null)
            return false;
        var buffs = ability.GetActiveBuffs();
        var board = data.trait == null ? null : Blackboard.Of(data.trait.blackboard);
        if (assignDirectionToBB)
        {
            board ??= new Blackboard();
            board.Assign("direction", (float)direction);
        }
        uint[] list = null;
        var target = targetTile.GetCharacter();
        if (target is not null)
            list = target.AddBuffs(buffs, this, ability, board, null, null);
        spawnDetailsTracker.overlapLikeOperationDetail.isOverlapLikeOperation = true;
        spawnDetailsTracker.overlapLikeOperationDetail.needSetCardStateAfterOverlapLikeOperation = _updateCardStateAfterOverlapLikeSpawn;
        if (_updateCardStateAfterOverlapLikeSpawn)
            spawnDetailsTracker.overlapLikeOperationDetail.newState = _newCardStateAfterOverlapLikeSpawn;
        return list != null && list.Length != 0; }
    [Rva(0xb2c520)] public virtual void SwitchCategory(EntityCategory inputCategory) { m_category = inputCategory; }
    [Rva(0xb31830)] public Token() { throw new NoImpl(0xb31830); }
}
