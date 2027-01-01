using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorTokenOrHost : AdvancedSelector
{
    public bool _checkBuff;
    public string _buffKey;
    public bool _isExcluded;
    public bool _checkInRange;
    public Func<Entity, bool> m_cachedCheckTargetInRange;

    public bool checkBuff
    {
        [Rva(0xa2a1c0)] get { return _checkBuff; }
    }
    public Character character { get; set; }
    [Rva(0xa29eb0)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator);character=owner as Character; }
    [Rva(0xa2a040)] public bool _CheckTargetInRange(Entity candidate) { return m_range.CheckTargetIn(candidate); }
    [Rva(0xa29a30)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { var result=BattleController.AllocateEntityList_DISPOSE();if(character==null)return result;if(_checkInRange&&m_range!=null){var tr=m_range.transform;var prev=tr.localPosition;tr.position=Map.instance.MapToWorldPosition(pos);m_cachedCheckTargetInRange??=_CheckTargetInRange;character.FetchTokenOrHost(128,result,m_cachedCheckTargetInRange);tr.localPosition=prev;}else character.FetchTokenOrHost(128,result,null);if(_checkBuff)for(int i=result.Count-1;i>=0;i--)if(result[i].ContainsBuff(_buffKey)==_isExcluded)result.RemoveAt(i);OnPostFilter(result);return result; }
    [Rva(0xa29e40)] public override List<Tile> FindTiles(Vector2 pos) { return null; }
    [Rva(0xa298f0)] public override bool CheckTargetIn(ILocatable target) { throw new NoImpl(0xa298f0); }
    [Rva(0xa2a0e0)] public AdvancedSelectorTokenOrHost() { throw new NoImpl(0xa2a0e0); }
}
