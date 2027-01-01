using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EmitProjectile : ActionNode, IActionNodeSource, IProjectileSource, IBuffSource
    {
        public Entity.MountPointType _mountPoint;
        public bool _emitOnRootTile;
        public Projectile.Event _ev;
        public ActionNode[] _actions;
        public bool _overwriteActions;
        public List<BuffData> _buffDataList;
        public bool _overwriteBuffs;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _targetPosFromBB;
        public string _projectileKey;
        public bool _useSourceAsProjectileSource;
        public bool _useProjectileAsTarget;
        public bool _useTargetAsStartPoint;
        public bool _useSourceProjectileAsStartPoint;
        public bool _startPosFromBB;
        public string _startPosRowKey;
        public string _startPosColKey;
        public bool _checkPosAsTile;
        public bool _extraBlackboard;
        public bool _overwriteBlackboard;
        public bool _useTileAsTarget;
        public bool _cacheAtkToActions;
        public bool _useSnapshotAbilityWhenFromBuff;
        public bool _useTargetRootTile;
        public bool _useAbilityTileSelector;
        public string _abilityName;
        public bool _useAbilityFromOther;
        public ActionTargetType _abilityOwner;
        public bool _dealHitTargetAfterCreate;
        public bool _forceDealHitTarget;

        public override SourceType allowedSource
        {
            [Rva(0x11b97c0)] get { return (SourceType)0x7; }
        }
        [Rva(0x11b8820)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var source=GetActionTarget(ref snapshot,_sourceType);if(source==null)return false;var key=blackboard.GetStringOrDefault("projectile",_projectileKey,true);if(string.IsNullOrEmpty(key))return false;var target=GetActionTarget(ref snapshot,_targetType);
            if(!_TryGetProjectileTarget(source,blackboard,ref snapshot,out var to))return false;var start=_GetProjectileStart(source,target,blackboard,ref snapshot);Ability a;
            if((int)sourceType==1){if(snapshot.buff==null || snapshot.buff.ability==null && !_useSnapshotAbilityWhenFromBuff)return false;a=_useSnapshotAbilityWhenFromBuff?snapshot.ability:snapshot.buff.ability;}
            else if((int)sourceType==2){if(snapshot.ability==null)return false;a=snapshot.ability;}else if((int)sourceType==4){if(snapshot.projectile==null || snapshot.projectile.ability==null)return false;a=snapshot.projectile.ability;}else return false;
            var p=_useSourceAsProjectileSource?BattleController.instance.CreateProjectileUseSourceAsProjectileSource(key,source,start,to,a,out _):BattleController.instance.CreateProjectile(key,source,start,to,a,out _);
            p.RegisterActions(_ev,_actions,!_overwriteActions,_cacheAtkToActions);p.RegisterBuffs(_buffDataList,!_overwriteBuffs);if(_extraBlackboard)p.RegisterExtraBlackboard(blackboard,!_overwriteBlackboard);if(_dealHitTargetAfterCreate && target!=null)p.DealHitTarget(target,_forceDealHitTarget);return true; }
        [Rva(0x11b8e30)] public ILocatable _GetProjectileStart(Entity source, Entity target, Blackboard blackboard, ref Context.Snapshot snapshot) { if(_emitOnRootTile)return source.rootTile;if(_useTargetAsStartPoint && target!=null)return target.GetMountPoint(_mountPoint);if(_useSourceProjectileAsStartPoint && snapshot.projectile!=null)return snapshot.projectile;
            if(_startPosFromBB && blackboard.TryGetInt(_startPosRowKey,out int row) && blackboard.TryGetInt(_startPosColKey,out int col) && (!_checkPosAsTile || Map.instance.CheckTileValid(row,col,MapLayer.DEFAULT)))return new FixedPosition(new GridPosition(row,col).asLocalPosition);return source.GetMountPoint(_mountPoint); }
        [Rva(0x11b8c60)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x11b8c60); }
        [Rva(0x11b8d90)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x11b8d90); }
        [Rva(0x11b8ce0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11b8ce0); }
        [Rva(0x11b9130)] public bool _TryGetProjectileTarget(Entity source, Blackboard blackboard, ref Context.Snapshot snapshot, out ILocatable projectileTarget) { var t=GetActionTarget(ref snapshot,_targetType);projectileTarget=t!=null?t.hitMountPoint:null;
            if(_targetPosFromBB){if(!blackboard.TryGetInt("row",out int row) || !blackboard.TryGetInt("col",out int col)){projectileTarget=null;return false;}if(_checkPosAsTile && !Map.instance.CheckTileValid(row,col,MapLayer.DEFAULT))return false;projectileTarget=new FixedPosition(new GridPosition(row,col).asLocalPosition);}
            if(_useProjectileAsTarget)projectileTarget=snapshot.projectile;if(!_useTileAsTarget)return true;if(_useTargetRootTile && t!=null && t.rootTile!=null){projectileTarget=t.rootTile;return true;}if(!_useAbilityTileSelector){projectileTarget=snapshot.tile;return true;}
            if(string.IsNullOrEmpty(_abilityName))return false;if(_useAbilityFromOther){source=GetActionTarget(ref snapshot,_abilityOwner);if(source==null)return false;}if(!source.TryFindFirstAttachedAbility(_abilityName,out var a,false) || a==null || a.selector==null)return true;
            var s=a.selector as TileSelector;if(s==null)return false;var tiles=s.FindTiles(source.mapPosition);if(tiles.Count!=1){projectileTarget=null;return false;}projectileTarget=tiles[0];return true; }
        [Rva(0x11b9660)] public EmitProjectile() { throw new NoImpl(0x11b9660); }
    }
}
