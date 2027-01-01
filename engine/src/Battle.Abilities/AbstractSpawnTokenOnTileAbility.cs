using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public abstract partial class AbstractSpawnTokenOnTileAbility : CastOnTileAbility, IActionNodeSource
{
    public SourceApplyWay _applyWay;
    public ActionArray _actions;

    public override SourceApplyWay applyWay
    {
        [Rva(0xf86890)] get { return _applyWay; }
    }
    [Rva(0xf86490)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0xf86490); }
    [Rva(0xf86530)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return (int)ev==4?_actions.Value:null; }
    public abstract void DoSpawnOnTile(Tile tile);
    [Rva(0xf865c0)] public override void OnCastOnTile(Tile tile, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { base.OnCastOnTile(tile,actions,buffs,attachments);var c=tile.GetCharacter();if(c!=null){OnCastOnTarget(c,actions,buffs,attachments);if(selector!=null)selector.OnCastedOnTarget(c);}DoSpawnOnTile(tile); }
    [Rva(0xf867e0)] public AbstractSpawnTokenOnTileAbility() { throw new NoImpl(0xf867e0); }
}
