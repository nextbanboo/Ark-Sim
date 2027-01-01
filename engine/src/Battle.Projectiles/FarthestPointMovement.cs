using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class FarthestPointMovement : AdvancedMovement
{
    public TargetHeightType _targetHeightType;
    public bool _useStartDirection;
    public bool _withinAbilityRange;
    public bool _useConstDirection;
    public SharedConsts.Direction _constDirection;
    public bool _useDirToTarget;
    public bool _useVerticalDir;
    public bool _useHorizontalDir;
    public bool _removeTraceTargetAtStart;
    public bool _useEightWaysDirection;
    public bool _useTraceTargetDirection;

    public bool NotUseStartDirection
    {
        [Rva(0xe39430)] get { return _useStartDirection == false; }
    }
    public bool NotUseTargetDirection
    {
        [Rva(0xe39490)] get { throw new NoImpl(0xe39490); }
    }
    public bool useConstDirection
    {
        [Rva(0xe395b0)] get { return _useConstDirection; }
    }
    public SharedConsts.Direction constDirection
    {
        [Rva(0xe394f0)] get { return _constDirection; }
    }
    public bool withinAbilityRange
    {
        [Rva(0xe39610)] get { return _withinAbilityRange; }
    }
    public TargetHeightType targetHeightType
    {
        [Rva(0xe39550)] get { return _targetHeightType; }
    }
    [Rva(0xe38ae0)] public override void OnInit(ILocatable start, ILocatable target) { base.OnInit(start,target);_SetTargetPosAndDirection(start,target); }
    [Rva(0xe38b90)] public void _SetTargetPosAndDirection(ILocatable start, ILocatable target) { if(source==null)return;var center=source.gridPosition;var dir=source.direction;int eight=0;
        if(_useConstDirection)dir=_constDirection;
        if(_useStartDirection){dir=MapUtil.ParseDirection(start.faceTo,0f);if(_useEightWaysDirection)eight=(int)MapUtil.ParseDirectionByEightWays(start.faceTo);}
        if(_useTargetDirection){dir=MapUtil.ParseDirection(target.faceTo,0f);if(_useEightWaysDirection)eight=(int)MapUtil.ParseDirectionByEightWays(target.faceTo);}
        if(_useDirToTarget)dir=MapUtil.ParseDirection(MapUtil.NormalizeDirectionToFourWays(target.mapPosition-start.mapPosition),0f);
        if(_useVerticalDir || _useHorizontalDir){var d=target.mapPosition-source.mapPosition;if(_useVerticalDir)d.x=0f;if(_useHorizontalDir)d.y=0f;dir=MapUtil.ParseDirection(MapUtil.NormalizeDirectionToFourWays(d),0f);}
        if(_useTraceTargetDirection && projectile.traceTarget!=null)dir=projectile.traceTarget.direction;if((int)dir==4)return;
        if(!_withinAbilityRange || !LitePhysicsUtil.TryGetFathestGridPosInBox(projectile.ability.rangeId,center,dir,out var cell))m_targetPos=m_originPos;
        else{m_targetPos.x=cell.asLocalPosition.x;m_targetPos.y=cell.asLocalPosition.y;switch((int)_targetHeightType){case 0:m_targetPos.z=m_originPos.z;break;case 1:m_targetPos.z=source.mapPositionV3.z;break;case 2:m_targetPos.z=Map.instance.GetTileHeight((TileData.HeightType)0);break;case 3:m_targetPos.z=Map.instance.GetTileHeight((TileData.HeightType)1);break;}}
        direction=_useEightWaysDirection?SharedConsts.EIGHT_WAYS[eight]:SharedConsts.FOUR_WAYS[(int)dir];if(_removeTraceTargetAtStart){projectile.SetTraceTarget(new FixedPosition(m_targetPos,direction));m_targetMountPoint=MountPoint.INVALID;} }
    [Rva(0xe393c0)] public FarthestPointMovement() { throw new NoImpl(0xe393c0); }

    public enum TargetHeightType
    {
        KEEP_ORIGIN = 0,
        SAME_AS_SOURCE = 1,
        LOWLAND = 2,
        HIGHLAND = 3,
    }
}
