using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct DeckSelector : IDeckSelector
{
    public ProfessionCategory categoryMask;
    public string filterTag;
    public string subprofessionTag;
    public bool onlySelectMe;
    public bool excludeMe;
    public string[] mapTags;
    public bool enableOverride;
    public bool excludeNotInHand;
    public bool excludeNotShowInCardList;
    public bool excludeHiddenByCardState;

    [Rva(0x71f060)] public DeckSelector(ProfessionCategory categoryMask, string filterTag, string subprofessionTag, bool onlySelectMe, bool excludeMe, List<string> mapTags, bool enableOverride, bool excludeNotInHand, bool excludeNotShowInCardList, bool excludeHiddenByCardState) : this() { throw new NoImpl(0x71f060); }
    [Rva(0x71ee90)] public bool Verify(Deck.Card candidateCard, Deck.Card sourceCard) { if(candidateCard==null||candidateCard.data==null)return false;if(excludeNotShowInCardList&&!candidateCard.isShowInCardList||excludeHiddenByCardState&&candidateCard.isHiddenByCardState)return false;if((mapTags?.Length??0)>0&&!BattleController.instance.ContainsOneOfMapTag(mapTags))return false;if(excludeMe&&candidateCard==sourceCard)return false;if(onlySelectMe)return candidateCard==sourceCard;if(!BattleUtil.CheckProfessionMask(categoryMask,candidateCard.data.profession,true))return false;if(!string.IsNullOrEmpty(filterTag)&&!candidateCard.data.CheckGroupTag(filterTag))return false;if(excludeNotInHand&&!candidateCard.isInHand)return false;if(!string.IsNullOrEmpty(subprofessionTag)&&!candidateCard.data.CheckSubprofessionTag(subprofessionTag))return false;return true; }
}
