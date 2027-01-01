using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class RangedAttackWithExtraActions : RangedAttack
{
    public Projectile.Event _actionEvent;
    public ActionArray _actions;
    public bool _overwriteAbilityActions;

    [Rva(0xf974e0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { List<Torappu.Battle.Action.ActionNode> l=null;if((int)ev==0&&!_overwriteAbilityActions&&(m_actions?.Count??0)>0){l=new List<Torappu.Battle.Action.ActionNode>();l.AddRange(m_actions);}if(ev==_actionEvent){var extra=_actions.Value;if((extra?.Length??0)>0){l??=new List<Torappu.Battle.Action.ActionNode>();l.AddRange(extra);}}IList<Torappu.Battle.Action.ActionNode> result=l==null?Array.Empty<Torappu.Battle.Action.ActionNode>():l;PreprocessActionsForProjectile(result);return result; }
    [Rva(0xf97440)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0xf97440); }
    [Rva(0xf976c0)] public RangedAttackWithExtraActions() { throw new NoImpl(0xf976c0); }
}
