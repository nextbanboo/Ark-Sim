using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TokenOrAdvancedSelector : AdvancedSelector
{
    public bool _includeOwner;
    public Func<Entity, bool> m_cachedCheckTargetInRange;

    public Character character { get; set; }
    [Rva(0xaaf210)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator);character=owner as Character; }
    [Rva(0xaaf370)] public bool _CheckTargetInRange(Entity candidate) { return m_range.CheckTargetIn(candidate); }
    [Rva(0xaaed40)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { var result=BattleController.AllocateEntityList_DISPOSE();if(character!=null){m_cachedCheckTargetInRange??=_CheckTargetInRange;character.FetchTokenOrHost(maxTargetNum,result,m_cachedCheckTargetInRange);if(_includeOwner)result.Add(character);}int original=result.Count;using(var targets=m_range.FindTargets_DISPOSE(pos,m_targetOptions,validateTargetFunc)){for(int i=0;i<targets.Count;i++){var e=targets[i];bool known=false;for(int j=0;j<original;j++)if(result[j]==e){known=true;break;}if(!known)result.Add(e);}}OnPostFilter(result);return result; }
    [Rva(0xaaebe0)] public override bool CheckTargetIn(ILocatable target) { return BattleUtil.CheckTokenAndHostRelationship(target as Character, character) || base.CheckTargetIn(target); }
    [Rva(0xaaf410)] public TokenOrAdvancedSelector() { throw new NoImpl(0xaaf410); }
}
