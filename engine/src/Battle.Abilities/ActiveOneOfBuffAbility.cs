using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ActiveOneOfBuffAbility : ActiveBuffAbility
{
    public List<BuffDataList> _extraBuffs;
    public int m_spellCnt;

    [Rva(0xf87de0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);m_spellCnt=0; }
    [Rva(0xf87ea0)] public override bool OnSpellStart() { if(m_spellCnt==0){if(!base.OnSpellStart())return false;++m_spellCnt;return true;}int idx=m_spellCnt-1;idx=idx<0?0:Math.Min(idx,_extraBuffs.Count-1);var item=_extraBuffs[idx];if(item.buffDatas!=null && item.buffDatas.Length!=0){if(!DoOnSpellStart(item.buffDatas))return false;++m_spellCnt;SetLifeTime(item.buffDatas);UpdateCooldown(true);return true;}return base.OnSpellStart(); }
    [Rva(0xf88020)] public override void Reset() { base.Reset();m_spellCnt=0; }
    [Rva(0xf880e0)] public ActiveOneOfBuffAbility() { throw new NoImpl(0xf880e0); }

    public partial class BuffDataList
    {
        public BuffData[] buffDatas;

        [Rva(0x52acc0)] public BuffDataList() { }
    }
}
