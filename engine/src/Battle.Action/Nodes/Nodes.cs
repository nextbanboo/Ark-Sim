using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    [Rva(0x109d720)] public static Entity GetActionTarget(ref Context.Snapshot snapshot, ActionTargetType targetType) { switch(targetType){case ActionTargetType.TARGET:return snapshot.target;case ActionTargetType.SOURCE:return snapshot.source;case ActionTargetType.BUFF_SOURCE:return snapshot.buff?.source;case ActionTargetType.BUFF_OWNER:return snapshot.buff?.owner;case ActionTargetType.MODIFIER_TARGET:return snapshot.modifier.target;case ActionTargetType.MODIFIER_SOURCE:return snapshot.modifier.source;case ActionTargetType.MAIN_TARGET:return snapshot.mainTarget;case ActionTargetType.MAINBUFF_SOURCE:return snapshot.mainBuff?.source;case ActionTargetType.PROJECTILE_SOURCE:return snapshot.projectile!=null?snapshot.projectile.source:null;case ActionTargetType.PROJECTILE_TRACETARGET:return snapshot.projectile!=null?snapshot.projectile.traceTarget:null;case ActionTargetType.ABILITY_OWNER:return snapshot.ability!=null?snapshot.ability.owner:null;case ActionTargetType.MODIFIER_ORIGINAL_SOURCE:return snapshot.modifier.originalSource;default:return null;} }
    [Rva(0x109dae0)] public static bool TryResolveActionBlackboard(Blackboard currentBlackboard, ActionBlackboardSource blackboardSource, ref Context.Snapshot snapshot, out Blackboard result) { result=(int)blackboardSource==0?currentBlackboard:(int)blackboardSource==1 && snapshot.projectile!=null?snapshot.projectile.sharedActionBlackboard:null;return result!=null; }
    [Rva(0x109d9c0)] public static bool TryResolveActionBlackboardKey(string constantKey, ActionBlackboardKeySource keySource, ActionTargetType keyTargetType, ref Context.Snapshot snapshot, out string result) { result=null;if((int)keySource==0)result=constantKey;else if((int)keySource==1){var x=GetActionTarget(ref snapshot,keyTargetType);if(x!=null && x.instanceUid!=0)result=x.instanceUid.ToString(System.Globalization.CultureInfo.InvariantCulture);}return !string.IsNullOrEmpty(result); }
    [Rva(0x109d590)] public static Vector2 GetActionSourcePos(ref Context.Snapshot snapshot) { if(snapshot.projectile!=null)return snapshot.projectile.sourceMapPos;if(snapshot.modifier.source!=null)return snapshot.modifier.source.mapPosition;if(snapshot.source!=null)return snapshot.source.mapPosition;return Vector2.zero; }
    [Rva(0x109e090)] public static bool _TryGetAct55SideAbility(ActionNode.SourceType sourceType, ref Context.Snapshot snapshot, out Ability ability) { throw new NoImpl(0x109e090); }
    [Rva(0x109dd90)] public static bool _TryChangeRouteEndPoint(Enemy enemy, GridPosition endGrid, bool useIndependentRoute) { throw new NoImpl(0x109dd90); }
    [Rva(0x109e3a0)] public static bool _TryGetLatestDeployedAllyCharacter(Character owner, out Character anchor) { throw new NoImpl(0x109e3a0); }
    [Rva(0x109e190)] public static bool _TryGetAnchorCharacter(Character owner, Blackboard blackboard, string anchorUidKey, bool useCachedAnchor, out Character anchor) { throw new NoImpl(0x109e190); }
    [Rva(0x109dba0)] public static GridPosition _GetDirectionOffset(SharedConsts.Direction direction) { throw new NoImpl(0x109dba0); }
    [Rva(0x109df40)] public static bool _TryGetAbilityForProjectile(ActionNode.SourceType sourceType, ref Context.Snapshot snapshot, out Ability ability) { throw new NoImpl(0x109df40); }
    [Rva(0x109dcc0)] public static bool _PipeSeparatedListContains(string list, string key) { throw new NoImpl(0x109dcc0); }
}
