using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Kalts2S3CheckAbleToLand : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1273c40)] get { return SourceType.ALL; }
        }
        [Rva(0x12736c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character;if(c==null || !c.alive)return false;if(snapshot.projectile!=null && snapshot.projectile.traceTargetMapPos.HasValue){var card=BattleController.instance.GetDeck(c).FindCard(c.cardUid);if(card==null)return false;var pos=snapshot.projectile.traceTargetMapPos.Value;var map=Map.instance;var tile=map.GetTile(map.WorldToGridPosition(map.MapToWorldPosition(pos)));
                var on=tile.GetCharacter();if(on!=null && on.FetchHost() as Character==c)on.Suicide(true,true);if(c.buildCondition.CheckBuildable(tile,c.data,false,false,card.overflowOccupiedCnt,c.playerSide,true))return true;}c.Suicide(true,true);return false; }
        [Rva(0x1273bd0)] public Kalts2S3CheckAbleToLand() { throw new NoImpl(0x1273bd0); }
    }
}
