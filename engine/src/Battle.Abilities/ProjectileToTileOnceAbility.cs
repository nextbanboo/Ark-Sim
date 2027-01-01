using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ProjectileToTileOnceAbility : ProjectileToTileAbility
{
    public TileSelector _subTileSelector;
    public List<Tile> m_cachedTiles;
    public bool _useSubSelector;

    public override TargetSelector selector
    {
        [Rva(0xfabaf0)] get { throw new NoImpl(0xfabaf0); }
    }
    [Rva(0xfab810)] public override void OnCastOnTile(Tile tile, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { throw new NoImpl(0xfab810); }
    [Rva(0xfab6e0)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0xfab6e0); }
    [Rva(0xfab920)] public override void Reset() { throw new NoImpl(0xfab920); }
    [Rva(0xfab650)] public void CastOnTileBySubSelector() { _useSubSelector=true;CastDirectly(null,true);_useSubSelector=false; }
    [Rva(0xfaba30)] public ProjectileToTileOnceAbility() { throw new NoImpl(0xfaba30); }
}
