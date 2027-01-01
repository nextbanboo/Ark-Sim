using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SecondaryFilterAdvancedSelector : AdvancedSelector
{
    public SecondaryFilterType _secondaryFilter;
    public string _filterTag;
    public string _buffKey;
    public bool _withoutThisBuff;
    public bool _filterBuffSource;
    public BuffKeyPair[] _buffKeyPairs;
    public string _excludeEnemyInRootTileAtFirst;

    public bool IsFilterTag
    {
        [Rva(0xa93690)] get { return _secondaryFilter == SecondaryFilterAdvancedSelector.SecondaryFilterType.SPECIFIED_FILTER_TAG; }
    }
    public bool IsFilterBuff
    {
        [Rva(0xa93630)] get { return _secondaryFilter == SecondaryFilterAdvancedSelector.SecondaryFilterType.SPECIFIED_BUFF; }
    }
    public bool IsFilterBuffPairOr
    {
        [Rva(0xa935d0)] get { return _secondaryFilter == SecondaryFilterAdvancedSelector.SecondaryFilterType.SPECIFIED_BUFF_PAIR_OR; }
    }
    [Rva(0xa92b00)] public override void OnPostFilter(List<Entity> candidates) {
        FilterUtil.Filter(candidates, owner, 128, _postFilter);
        if (!string.IsNullOrEmpty(_excludeEnemyInRootTileAtFirst))
        {
            for (int i = candidates.Count - 1; i >= 0; i--)
                if (_CheckEnemies(candidates[i].rootTile.GetEnemies())) candidates.RemoveAt(i);
        }
        if (maxTargetNum < 2 && !_sortByTauntAtLast)
        {
            for (int i = 0; i < candidates.Count; i++)
            {
                if (!_CheckSecondFilter(candidates[i])) continue;
                for (int j = candidates.Count - 1; j >= 0; j--)
                    if (!_CheckSecondFilter(candidates[j])) candidates.RemoveAt(j);
                break;
            }
        }
        else
        {
            int selected = 0;
            for (int i = 0; i < candidates.Count; i++)
            {
                if (!_CheckSecondFilter(candidates[i])) continue;
                Entity previous = candidates[selected];
                candidates[selected] = candidates[i];
                candidates[i] = previous;
                selected++;
            }
            if (_sortByTauntAtLast)
            {
                __c.__9__15_0 ??= new Comparison<Entity>(__c.__9._OnPostFilter_b__15_0);
                CollectionExtensions.StableBubbleSort(candidates, __c.__9__15_0, -1);
            }
        }
        CollectionExtensions.Shrink(candidates, maxTargetNum);
    }
    [Rva(0xa92f70)] public bool _CheckEnemies(DoubleBufferedList<ObjectPtr<Enemy>> enemies) { throw new NoImpl(0xa92f70); }
    [Rva(0xa931a0)] public bool _CheckSecondFilter(Entity entity) { switch(_secondaryFilter){case SecondaryFilterType.FLY_FIRST:return entity.changeableMotionMode==MotionMode.FLY;case SecondaryFilterType.RANGED_APPLYWAY_FIRST:return (entity.allApplyWay & SourceApplyWay.RANGED)!=0;case SecondaryFilterType.MELEE_APPLYWAY_FIRST:return (entity.allApplyWay&SourceApplyWay.MELEE)!=0;case SecondaryFilterType.SPECIFIED_FILTER_TAG:return entity.CheckHasFilterTag(_filterTag);case SecondaryFilterType.SPECIFIED_BUFF:bool found=_filterBuffSource?entity.ContainsBuffFromCertainSource(_buffKey,owner):entity.ContainsBuff(_buffKey);return _withoutThisBuff?!found:found;case SecondaryFilterType.SPECIFIED_BUFF_PAIR_OR:bool hit=false;if(_buffKeyPairs!=null)for(int i=0;i<_buffKeyPairs.Length;i++){var p=_buffKeyPairs[i];if(string.IsNullOrEmpty(p.ownerBuffKey)){if(string.IsNullOrEmpty(p.targetBuffKey))return true;hit=entity.ContainsBuff(p.targetBuffKey)||hit;}else if(string.IsNullOrEmpty(p.targetBuffKey))hit|=owner.ContainsBuff(p.ownerBuffKey);else if(owner.ContainsBuff(p.ownerBuffKey))hit=hit||entity.ContainsBuff(p.targetBuffKey);}return hit;default:throw new ArgumentOutOfRangeException();} }
    [Rva(0xa93520)] public SecondaryFilterAdvancedSelector() { throw new NoImpl(0xa93520); }

    public enum SecondaryFilterType
    {
        FLY_FIRST = 0,
        RANGED_APPLYWAY_FIRST = 1,
        SPECIFIED_FILTER_TAG = 2,
        SPECIFIED_BUFF = 3,
        SPECIFIED_BUFF_PAIR_OR = 4,
        MELEE_APPLYWAY_FIRST = 5,
    }

    public partial struct BuffKeyPair
    {
        public string ownerBuffKey;
        public string targetBuffKey;

    }
}
