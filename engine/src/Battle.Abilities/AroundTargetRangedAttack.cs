using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AroundTargetRangedAttack : RangedAttack
{
    public const string NEXT_PROJECTILE_KEY = "next_projectile_key";
    public int _projectileCnt;
    public float _projectileAroundRadius;
    public bool _clearProjectilesWhenDetached;
    public bool _createNewProjectileWhenCastOnTarget;
    public bool _useCharacterDirectionAsForward;
    public List<ILocatable> m_projectileStartPos;
    public int m_projectileCnt;
    public float m_projectileAroundRadius;
    public List<ObjectPtr<Projectile>> m_projectilesKeepPosList;
    public string m_nextProjectileKey;
    public FP m_changeAtkScale;
    public bool m_keepLastPos;

    [Rva(0xf6f920)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);m_projectileCnt=blackboard.GetIntOrDefault("cnt",_projectileCnt,true);m_projectileAroundRadius=blackboard.GetFloatOrDefault("range_radius",_projectileAroundRadius,true); }
    [Rva(0xf71100)] public void _ModifyAtkScaleWhenCreateProjectile() { m_changeAtkScale=blackboard.GetFpOrDefault("atk_scale",(FP)0,true);ApplyAtkScale(m_changeAtkScale,true,false); }
    [Rva(0xf70230)] public override void OnCastStart() { if(_createNewProjectileWhenCastOnTarget){int prior=m_projectileCnt;m_projectileCnt=blackboard.GetIntOrDefault("cnt",prior,true);m_keepLastPos=m_projectileCnt==prior;m_projectileAroundRadius=blackboard.GetFloatOrDefault("range_radius",m_projectileAroundRadius,true);m_nextProjectileKey=blackboard.GetStringOrDefault(NEXT_PROJECTILE_KEY,string.Empty,true);m_projectilesKeepPosList.Clear();m_projectilesKeepPosList.AddRange(m_projectiles);}m_projectiles.Clear();m_projectileStartPos.Clear();base.OnCastStart(); }
    [Rva(0xf6fbc0)] public override void OnCastOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { if(_createNewProjectileWhenCastOnTarget){for(int i=(m_projectilesKeepPosList?.Count??0)-1;i>=0;i--){if(m_keepLastPos)m_projectileStartPos.Add(new FixedPosition(MapUtil.WorldToMapPosV3(m_projectilesKeepPosList[i].Lock().worldPosition)));m_projectilesKeepPosList[i].Lock().Interrupt();}_ModifyAtkScaleWhenCreateProjectile();}_CalculateProjectilesStartPos(target.rootTile.worldPosition);for(int i=0;i<m_projectileCnt;i++){m_projectiles.Add(_CreateAroundProjectile(target.footMountPoint,out var fake,i));if(fake!=null)m_projectiles.Add(fake);} }
    [Rva(0xf70480)] public override void OnDetached() { base.OnDetached();if(_clearProjectilesWhenDetached)ClearProjectile(); }
    [Rva(0xf6fa60)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0xf6fa60); }
    [Rva(0xf70520)] public override void Reset() { base.Reset();m_projectiles.Clear();m_projectileStartPos.Clear(); }
    [Rva(0xf6fb40)] public override string GetProjectileKey() { return !string.IsNullOrEmpty(m_nextProjectileKey)?m_nextProjectileKey:_projectileKey; }
    [Rva(0xf70fa0)] public Projectile _CreateAroundProjectile(ILocatable target, out Projectile fakeProjectile, int projectileIndex) { return BattleController.instance.CreateProjectile(GetProjectileKey(),owner,m_projectileStartPos[projectileIndex],target,this,out fakeProjectile); }
    [Rva(0xf708d0)] public void _CalculateProjectilesStartPos(Vector3 target) { if(m_projectileCnt<=0||(m_keepLastPos&&m_projectileStartPos!=null&&m_projectileStartPos.Count!=0))return;m_projectileStartPos.Clear();var end=target+new Vector3(0f,m_projectileAroundRadius,0f);float step=360f/m_projectileCnt;for(int i=0;i<m_projectileCnt;i++){var rot=Quaternion.AngleAxis((i+1)*step,Vector3.forward)*_CalculateProjectilesStartDirection();var delta=end-target;var face=rot*delta.normalized;float distance=(float)Math.Sqrt(delta.y*delta.y+delta.x*delta.x+delta.z*delta.z);var p=target+face*distance;m_projectileStartPos.Add(new FixedPosition(MapUtil.WorldToMapPosV3(p)));} }
    [Rva(0xf70680)] public Quaternion _CalculateProjectilesStartDirection() { if(!_useCharacterDirectionAsForward)return Quaternion.identity;return (int)owner.direction switch{0=>Quaternion.identity,1=>Quaternion.AngleAxis(-90f,Vector3.forward),2=>Quaternion.AngleAxis(180f,Vector3.forward),3=>Quaternion.AngleAxis(90f,Vector3.forward),_=>throw new ArgumentOutOfRangeException()}; }
    [Rva(0xf71250)] public AroundTargetRangedAttack() { throw new NoImpl(0xf71250); }
}
