using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BlockedOrAdvancedSelector : BlockedBaseSelector
{
    public bool _limitedMaxTargetNumToBlockedCnt;
    public bool _allowZeroBlockCntLimit;
    public List<Entity> m_tmpList;

    public IBlocker blocker { get; set; }
    public bool limitedMaxTargetNumToBlockedCnt
    {
        [Rva(0xa3a230)] get { return _limitedMaxTargetNumToBlockedCnt; }
    }
    public bool allowZeroBlockCntLimit
    {
        [Rva(0xa3a170)] get { return _allowZeroBlockCntLimit; }
    }
    [Rva(0xa39f20)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator); owner.AsValidIBlocker(out var found); blocker=found; }
    [Rva(0xa39950)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { int max=maxTargetNum; if(_limitedMaxTargetNumToBlockedCnt)max=BattleUtil.LimitMaxNumToBlockCnt(max,owner.blockCnt,_allowZeroBlockCntLimit); var output=BattleController.AllocateEntityList_DISPOSE();m_tmpList=output;if(owner.alive&&blocker!=null) { var bl=blocker.blockedEnemies;for(int i=0;i<bl.Count&&output.Count<max;i++){var e=bl[i]; if(ValidateTarget(e)) output.Add(e);} } if(output.Count<max) {using(var extra=base.DoFindTargets_DISPOSE(pos)){for(int i=0;i<extra.Count&&output.Count<max;i++)output.Add(extra[i]);}}m_tmpList=null;return output; }
    [Rva(0xa398d0)] public ReusableList<Entity> DoBaseFindTargets_DISPOSE(Vector2 pos) { throw new NoImpl(0xa398d0); }
    [Rva(0xa3a060)] public override bool ValidateTarget(Entity target) { return base.ValidateTarget(target) && !(m_tmpList?.Contains(target) ?? false); }
    [Rva(0xa3a110)] public BlockedOrAdvancedSelector() { throw new NoImpl(0xa3a110); }
}
