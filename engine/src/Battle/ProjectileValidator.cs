using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ProjectileValidator : MonoBehaviour
{
    public SideType _targetSide;
    public bool _verifyProjectileType;
    public Projectile.ProjectileType _projectileType;
    public bool _graphicExclude;
    public List<string> _projectileKeys;
    public bool _onlySourceIsMe;
    public SideType m_targetSideMask;

    [Rva(0xad7f30)] public virtual void SetData(Entity owner, Blackboard blackboard) { m_targetSideMask=BattleUtil.ConvertSideType(owner.side,_targetSide); }
    [Rva(0xad7fd0)] public bool VerifyTarget(Entity owner, Projectile target) { return (m_targetSideMask&target.side)==target.side&&(!_verifyProjectileType||target.projectileType==_projectileType)&&(!_graphicExclude||(int)target.type!=2)&&(_projectileKeys==null||_projectileKeys.Count==0||_projectileKeys.Contains(target.key))&&(!_onlySourceIsMe||target.source==owner&&owner!=null); }
    [Rva(0xad81b0)] public ProjectileValidator() { throw new NoImpl(0xad81b0); }
}
