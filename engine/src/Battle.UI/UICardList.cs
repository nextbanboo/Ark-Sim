using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UI;

public partial class UICardList : UnityEngine.EventSystems.UIBehaviour
{
    public Torappu.UI.EasyInstancePool _instancePool;
    public UnityEngine.UI.ToggleGroup _toggleGroup;
    public UnityEngine.UI.LayoutGroup _layoutGroup;
    public UIFollower _cardHighlighter;
    public UnityEngine.UI.ScrollRect _scrollRect;
    public Vector2 _cardWidthRange;
    public Torappu.UI.EasyInstancePool _cardEffectHolderPool;
    public RectTransform m_layoutRectTransform;
    public UICard m_activeCard;
    public UICard m_hoverCard;
    public CardListTweener m_cardTweener;
    public List<UICard.IUICardPlugin> m_pluginPrefabs;
    public Transform m_talentCardPluginRoot;
    public List<UICard> m_uiCards;
    public const float CARD_TOGGLE_WIDTH = 120f;

    public int cardCnt
    {
        [Rva(0x13145e0)] [Visual] get { return default; }
    }
    public UICard activeCard
    {
        [Rva(0x1314580)] [Visual] get { return default; }
    }
    public UnityEngine.UI.ToggleGroup toggleGroup
    {
        [Rva(0x1314790)] [Visual] get { return default; }
    }
    public UIFollower cardHighlighter
    {
        [Rva(0x1314660)] [Visual] get { return default; }
    }
    public RectTransform layoutRectTransform
    {
        [Rva(0x13146c0)] [Visual] get { return default; }
    }
    [Rva(0x13117b0)] [Visual] public bool TryGetCardScreenPos(int index, out Vector3 pos) { pos = default; return default; }
    [Rva(0x1311570)] [Visual] public bool TryGetCardScreenPosByUniqueId(uint cardUid, out Vector3 pos) { pos = default; return default; }
    [Rva(0x1311320)] [Visual] public bool TryGetCardScreenPosByCharId(string charId, out Vector3 pos) { pos = default; return default; }
    [Rva(0x1310ce0)] [Visual] public void OnDrag(UICard uiCard, UnityEngine.EventSystems.PointerEventData eventData) { }
    [Rva(0x13105f0)] [Visual] public void OnBeginDrag(UICard uiCard, UnityEngine.EventSystems.PointerEventData eventData) { }
    [Rva(0x1310d80)] [Visual] public void OnEndDrag(UICard uiCard, UnityEngine.EventSystems.PointerEventData eventData) { }
    [Rva(0x1310a90)] [Visual] public void OnCardToggled(UICard uiCard) { }
    [Rva(0x1310860)] [Visual] public void OnCardSelected(UICard uiCard) { }
    [Rva(0x1310760)] [Visual] public void OnCardHover(UICard uiCard, bool isHover) { }
    [Rva(0x1311ad0)] [Visual] public void UpdateToggleGroup(bool isEnabled) { }
    [Rva(0x130ff20)] [Visual] public static void ClearSelectedCards(List<UICard> selectedCards) { }
    [Rva(0x1311a10)] [Visual] public void UnSelectActiveCard() { }
    [Rva(0x1310f30)] [Visual] public void OnUpdate() { }
    [Rva(0x130f970)] [Visual] public void AttachPlugin(UICard.IUICardPlugin pluginPrefabRef) { }
    [Rva(0x1310240)] [Visual] public void DetachPlugin(UICard.IUICardPlugin pluginPrefabRef) { }
    [Rva(0x1312a80)] [Visual] public void _OnCardRecycle(object cardObj) { }
    [Rva(0x130fb60)] [Visual] public void AttachTalentPlugin(UIPluginTalent.UnitTalentUIPlugin pluginPrefabRef, Character source, UIPluginTalent pluginTalent) { }
    [Rva(0x1310470)] [Visual] public bool HasTalentPlugin(string pluginId) { return default; }
    [Rva(0x13102e0)] [Visual] public void DetachTalentPlugin(UIPluginTalent.UnitTalentUIPlugin pluginPrefabRef) { }
    [Rva(0x1313410)] [Visual] public void _RefreshCardList(IList<Deck.Card> cards) { }
    [Rva(0x1311c20)] [Visual] public void _ApplySelectCardModeToggleGroup() { }
    [Rva(0x13125f0)] [Visual] public void _OnBeforeCardlistRefresh(UICard card, Dictionary<uint, GameObject> cardAnimCache, Dictionary<uint, string> animKeyCache) { }
    [Rva(0x1314160)] [Visual] public void _RefreshCardPlugins() { }
    [Rva(0x1314240)] [Visual] public void _RefreshCardTweener(bool forceRebuild, bool isRefreshList) { }
    [Rva(0x13103c0)] [Visual] public int GetMaxVisibleCnt() { return default; }
    [Rva(0x13131f0)] [Visual] public void _RefreshCardCost(Deck.Card card) { }
    [Rva(0x1313300)] [Visual] public void _RefreshCardEffect(Deck.Card card) { }
    [Rva(0x13130e0)] [Visual] public void _RefreshCardAppearanceE(Deck.Card card) { }
    [Rva(0x1314330)] [Visual] public void _UpdateRectTransform() { }
    [Rva(0x13127c0)] [Visual] public void _OnBlinkCard(object arg) { }
    [Rva(0x1310060)] [Visual] public void CollectToggledCardOrSelectedCard(ref List<uint> cardUids) { }
    [Rva(0x13106f0)] [Visual] public void OnCanvasHierarchyChanged() { }
    [Rva(0x1310e50)] [Visual] public void OnRectTransformDimensionsChange() { }
    [Rva(0x1310ec0)] [Visual] public void OnTransformParentChanged() { }
    [Rva(0x130fdd0)] [Visual] public void Awake() { }
    [Rva(0x1310fa0)] [Visual] public void Start() { }
    [Rva(0x13125a0)] [Visual] public static PlayerSide _GetDeckBindSide() { return default; }
    [Rva(0x1310bd0)] [Visual] public void OnDestroy() { }
    [Rva(0x1312b40)] [Visual] public void _OnDeckCreated(object arg) { }
    [Rva(0x1311ce0)] [Visual] public void _BindDeckEvents(Deck deck) { }
    [Rva(0x1312150)] [Visual] public void _ClearDeckEvents(Deck deck) { }
    [Rva(0x1312d70)] [Visual] public void _OnPlayCardAnim(Deck.Card card, string animName) { }
    [Rva(0x1314470)] [Visual] public UICardList() { }

    public partial class CardListTweener {
    } // Empty shell: not translated
}
