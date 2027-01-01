using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Kalts2StatesRecorder : BasicSkill.Behaviour
{
    public List<string> _cardBuffKeyList;
    public string _deckEffectBuffKey;
    public string _cardBuildableCheckerBuffKey;
    public string _dynamicBuildConditionMaskBBKey;
    public string _inherateProgressFromSharedBlackboardBBKey;
    public string _affectedCardCntKey;
    public string _affectedCardUIDKey_1;
    public string _affectedCardUIDKey_2;
    public bool m_isCharacterResapwn;
    public int m_affectedCardCntInheritated;
    public int m_affectedCardCntRecorded;
    public uint m_affectedCardUid_1;
    public uint m_affectedCardUid_2;

    [Rva(0x9d8940)] public override void OnInit() { m_affectedCardCntInheritated=0;m_affectedCardCntRecorded=0;m_affectedCardUid_1=0;m_affectedCardUid_2=0;if(owner==null)return;owner.sharedData.blackboard.TryGetBool(_inherateProgressFromSharedBlackboardBBKey,out m_isCharacterResapwn);if(m_isCharacterResapwn){owner.sharedData.blackboard.TryGetInt(_affectedCardCntKey,out m_affectedCardCntInheritated);_TryReadCardUidFromSharedBlackboard(_affectedCardUIDKey_1,out m_affectedCardUid_1);_TryReadCardUidFromSharedBlackboard(_affectedCardUIDKey_2,out m_affectedCardUid_2);}m_affectedCardCntRecorded+=m_affectedCardCntInheritated;var bb=_GetSharedBlackboard();if(bb!=null){bb.Assign(_affectedCardCntKey,0f);string zero=HGString.UInt2Str(0);bb.Assign(_affectedCardUIDKey_1,zero);bb.Assign(_affectedCardUIDKey_2,zero);} }
    [Rva(0x9d8bc0)] public override void OnOwnerFinish(Entity.FinishReason reason) { if (reason == (Entity.FinishReason)0xb) return; Kalts2S3ClearExtraBuildableChecker(); Kalts2S3ApplyPunishCardBuff(); Kalts2ResetCardRecord(); }
    [Rva(0x9d8560)] public void Kalts2ResetCardRecord() { m_affectedCardCntRecorded = 0; m_affectedCardUid_1 = 0; m_affectedCardUid_2 = 0; }
    [Rva(0x9d85c0)] public void Kalts2S3ApplyPunishCardBuff() { if (m_affectedCardCntRecorded <= 0) return; var deck = _TryGetOwnerDeck(); if (deck == null) return; _TryApplyPunishCardBuffByUid(deck, m_affectedCardUid_1); if (m_affectedCardCntRecorded == 2) _TryApplyPunishCardBuffByUid(deck, m_affectedCardUid_2); }
    [Rva(0x9d8660)] public void Kalts2S3ClearExtraBuildableChecker() { if (m_affectedCardCntRecorded <= 0) return; var deck = _TryGetOwnerDeck(); if (deck == null) return; deck.FindCard(m_affectedCardUid_1)?.RemoveCardBuffByKey(_cardBuildableCheckerBuffKey); if (m_affectedCardCntRecorded == 2) deck.FindCard(m_affectedCardUid_2)?.RemoveCardBuffByKey(_cardBuildableCheckerBuffKey); }
    [Rva(0x9d8720)] public void Kalts2S3RegisterExtraBuildableChecker(uint cardUid) { var card = _TryGetOwnerDeck()?.FindCard(cardUid);
        if (card == null)
            return;
        var board = new Blackboard();
        board.Assign(_dynamicBuildConditionMaskBBKey, 2f);
        _DoCreateCardBuff(board, card, _cardBuildableCheckerBuffKey, Deck.Card.CardBuff.LifeType.UNTIL_NEXT_SPAWN, false)?.SetExtraCardBuildableChecker(_CheckKalts2ExtraBuildable); }
    [Rva(0x9d84d0)] public void AssignAffectedCardInfo(uint cardUid) { int n = ++m_affectedCardCntRecorded; if (n == 1) m_affectedCardUid_1 = cardUid; else if (n == 2) m_affectedCardUid_2 = cardUid; }
    [Rva(0x9d8dd0)] public void RecordCardInfoToSharedBlackboard() { var board = _GetSharedBlackboard(); if (board == null) return; board.Assign(_affectedCardCntKey, (float)m_affectedCardCntRecorded); board.Assign(_affectedCardUIDKey_1, HGString.UInt2Str(m_affectedCardUid_1)); board.Assign(_affectedCardUIDKey_2, HGString.UInt2Str(m_affectedCardUid_2)); }
    [Rva(0x9d8ee0)] public bool _CheckKalts2ExtraBuildable(object param) { if (owner == null || !owner.alive) return false; var tile = param as Tile; return tile != null && owner.hasRangeToShow && owner.rangeToShow.CheckTargetIn(tile); }
    [Rva(0x9d9240)] public Deck.Card.CardBuff _DoCreateCardBuff(Blackboard blackboard, Deck.Card card, string key, Deck.Card.CardBuff.LifeType lifeType, bool isRatio) { if (!BattleController.hasInstance || card == null) return null; var buff = BattleController.instance.CreateCardBuffWithBlackboardByCardBuffKey(key, blackboard, card, lifeType, isRatio); if (buff != null) card.AddCardBuff(buff); return buff; }
    [Rva(0x9d9460)] public void _ResetSharedData() { var board = _GetSharedBlackboard(); if (board == null) return; board.Assign(_affectedCardCntKey, 0f); var zero = HGString.UInt2Str(0); board.Assign(_affectedCardUIDKey_1, zero); board.Assign(_affectedCardUIDKey_2, zero); }
    [Rva(0x9d9700)] public bool _TryReadCardUidFromSharedBlackboard(string key, out uint cardUid) { cardUid = 0; var board = _GetSharedBlackboard(); return board != null && board.TryGetString(key, out var s) && !string.IsNullOrEmpty(s) && uint.TryParse(s, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out cardUid); }
    [Rva(0x9d9540)] public void _TryApplyPunishCardBuffByUid(Deck deck, uint cardUid) { if (deck == null || cardUid == 0) return; var card = deck.FindCard(cardUid); if (card != null) _DoApplyPunishCardBuff(card); }
    [Rva(0x9d9090)] public void _DoApplyPunishCardBuff(Deck.Card card) { foreach (var key in _cardBuffKeyList) if (!string.IsNullOrEmpty(key)) card.FinishCardBuffByKey(key); card.FinishDeckBuffByKey(_deckEffectBuffKey); }
    [Rva(0x9d95f0)] public Deck _TryGetOwnerDeck() { return owner != null && BattleController.hasInstance ? BattleController.instance.GetDeck(owner) : null; }
    [Rva(0x9d9370)] public Blackboard _GetSharedBlackboard() { if(owner==null || owner.sharedData==null)return null;return owner.sharedData.blackboard; }
    [Rva(0x9d9800)] public Kalts2StatesRecorder() { throw new NoImpl(0x9d9800); }
}
