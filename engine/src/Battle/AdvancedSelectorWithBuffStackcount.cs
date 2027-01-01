using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithBuffStackcount : AdvancedSelector
{
    public string _buffKey;
    public uint _buffStackcount;
    public bool _keepMinistAsCnt;
    public bool notCheckContainsBuff;
    public CompareType _compareType;
    public bool _checkBuffSource;
    public uint m_buffStackCnt;

    [Rva(0xa2aba0)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator);m_buffStackCnt=_buffStackcount; }
    [Rva(0xa2ab10)] public override void OnPostFilter(List<Entity> candidates) { _CheckBuff(candidates);base.OnPostFilter(candidates); }
    [Rva(0xa2ac50)] public void _CheckBuff(List<Entity> candidates) { if(string.IsNullOrEmpty(_buffKey))return;if(_keepMinistAsCnt){uint min=uint.MaxValue;foreach(var e in candidates){uint n=unchecked((uint)(_checkBuffSource?e.GetBuffStackCountFromCertainSource(_buffKey,owner):e.GetBuffStackCount(_buffKey)));if(n<min)min=n;}m_buffStackCnt=min;}for(int i=(candidates?.Count??0)-1;i>=0;--i){var t=candidates[i];if(t.ContainsBuff(_buffKey)||notCheckContainsBuff){var cmp=MathUtil.GetCompareFuncFP(_compareType);int n=_checkBuffSource?candidates[i].GetBuffStackCountFromCertainSource(_buffKey,owner):candidates[i].GetBuffStackCount(_buffKey);if(cmp((FP)n,(FP)(long)m_buffStackCnt))continue;}candidates.RemoveAt(i);} }
    [Rva(0xa2b020)] public AdvancedSelectorWithBuffStackcount() { throw new NoImpl(0xa2b020); }
}
