using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CardIconWithNumPluginTalent : CommonUICardPluginTalent
{
    public string _iconId;
    public string _filterStackedDeckBuffKey;
    public bool _alsoDisplayNumByBuffKey;
    public bool _useTokenCardAsSourceCard;
    public DeckSelector _deckSelector;
    public CardUtil.SelectOrderMask _selectOrder;
    public List<CardUtil.SelectOrderSelector> _extraCheckGroups;
    public TargetValidator _showValidator;

    public string iconId
    {
        [Rva(0x9f6770)] get { return _iconId; }
    }
    [Rva(0x9f60b0)] public override void AssignData(TalentData data, Unit owner, UnitDataFlowConfig.Delta modifier) { base.AssignData(data,owner,modifier);if(_showValidator!=null)_showValidator.SetData(owner,internalBlackboard,false); }
    [Rva(0x9f61b0)] public virtual int GetIconNum(Deck.Card card) { throw new NoImpl(0x9f61b0); }
    [Rva(0x9f6250)] public virtual bool NeedShow(Deck.Card card) { throw new NoImpl(0x9f6250); }
    [Rva(0x9f66d0)] public CardIconWithNumPluginTalent() { throw new NoImpl(0x9f66d0); }
}
