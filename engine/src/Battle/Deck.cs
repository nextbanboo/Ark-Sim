using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Deck : IComparer<Deck.Card>, IComparer<Deck.DeckAruaWrapper>
{
    public Action<Card[]> onCardListChanged;
    public Action<Card> onCardCostChanged;
    public Action<Card> onCardEffectChanged;
    public Action<Card> onCardAppearanceChangedE;
    public Action<GridPosition, SharedConsts.Direction, Card> onCardSpawn;
    public Action<Card, string> onPlayCardAnim;
    public Dictionary<uint, Card> m_cardMap;
    public Dictionary<uint, TokenCard> m_tokenMap;
    public Card[] m_cards;
    public SpawnDetailsTracker m_spawnDetailsTracker;
    public bool m_needUpdateDeckAura;
    public List<DeckModifier> m_deckModifiers;
    public List<Card.RuntimeCostModifier> m_deckLikeRuntimeCostModifiers;
    public List<Card.MiscSettingModifier> m_deckMiscModifier;
    public Dictionary<string, RectTransform> m_loadedCardEffectPlugins;
    public bool m_shouldSortThisFrame;
    public List<DeckAruaWrapper> m_deckAuras;
    public bool m_isInDeckAuraLock;
    public bool m_shouldSortDeckAfterCostChange;
    public DeckRawCostOverrideManager m_rawCostOverrideManager;
    public DeckManagedCardBuffController m_managedCardBuffController;

    public List<DeckModifier> deckModifiers
    {
        [Rva(0x7111e0)] get { return m_deckModifiers; }
        [Rva(0x711600)] set { m_deckModifiers = value; }
    }
    public List<Card.RuntimeCostModifier> deckLikeRuntimeCostModifiers
    {
        [Rva(0x711120)] get { return m_deckLikeRuntimeCostModifiers; }
        [Rva(0x711500)] set { m_deckLikeRuntimeCostModifiers = value; }
    }
    public List<Card.MiscSettingModifier> deckMiscModifier
    {
        [Rva(0x711180)] get { return m_deckMiscModifier; }
        [Rva(0x711580)] set { m_deckMiscModifier = value; }
    }
    public Card[] cards
    {
        [Rva(0x7110c0)] get { return m_cards; }
        [Rva(0x711480)] set { m_cards = value; }
    }
    public int initCostUp { get; set; }
    public int initMinCostUp { get; set; }
    public int initCharacterLimitUp { get; set; }
    public Options options { get; set; }
    public PlayerSide playerSide { get; set; }
    public DeckManagedCardBuffController managedCardBuffController
    {
        [Rva(0x711360)] get { return m_managedCardBuffController; }
    }
    [Rva(0x710870)] public Deck(BattlePlayerData playerData, Options options, PlayerSide playerSide) { throw new NoImpl(0x710870); }
    public void _PreprocessOverrideableModifiers<T>(List<T> modifiers) where T : IOverrideableDeckModifier
    { // Keep only the largest one for the same key
        int n=modifiers?.Count??0;for(int i=0;i<n;i++)modifiers[i].overrideValid=true;
        for(int i=0;i<n;i++)
        {
            var a=modifiers[i];if(!a.overrideValid||string.IsNullOrEmpty(a.overrideKey))continue;var top=a.overridePriority;
            for(int j=i+1;j<n;j++){var b=modifiers[j];if(!b.overrideValid||!string.Equals(b.overrideKey,a.overrideKey))continue;var p=b.overridePriority;if(p>top){top=p;a.overrideValid=false;}else b.overrideValid=false;}
        }
        for(int i=n-1;i>=0;i--)if(!modifiers[i].overrideValid)modifiers.RemoveAt(i);
    }
    [Rva(0x70cf40)] public void PreprocessDeck() { throw new NoImpl(0x70cf40); }
    [Rva(0x70d6b0)] public void RechargeToken(uint uid, int count, Card.RechargeTiming timing, bool refreshRemainingCnt) { if(m_tokenMap.TryGetValue(uid,out var token)){token.Recharge(count,timing,refreshRemainingCnt);OnCardListChanged(token);} }
    [Rva(0x70d970)] public void RechargeToken(string key, int count, Card.RechargeTiming timing, bool refreshRemainingCnt) { throw new NoImpl(0x70d970); }
    [Rva(0x70e2b0)] public void RefreshTokenDeployAndDeckStackCnt(uint uid, int maxDeployCntAddition, int maxDeckStackCntAddition) { if (!m_tokenMap.TryGetValue(uid, out var card)) return; card.RefreshTokenDeployAndDeckStackCnt(maxDeployCntAddition, maxDeckStackCntAddition); OnCardListChanged(card); }
    [Rva(0x70bd20)] public void ForceRechargeToken(string key, int count, Card.RechargeTiming timing) { throw new NoImpl(0x70bd20); }
    [Rva(0x70ba50)] public void ForceRechargeToken(uint uid, int count, Card.RechargeTiming timing, bool refreshRemainingCnt) { throw new NoImpl(0x70ba50); }
    [Rva(0x70e910)] public void ResetTokenRespawnTime(uint uid, bool waitFirstPeriod) { throw new NoImpl(0x70e910); }
    [Rva(0x70dbd0)] public void RecycleCard(uint instanceUid) { if(!m_cardMap.TryGetValue(instanceUid,out var card))return;card.OnRecycle();if(_TryGetToken(card,out var token))token.OnHostRecycled();OnCardListChanged(card); }
    [Rva(0x70e020)] public void RecycleTokenCard(uint instanceUid) { throw new NoImpl(0x70e020); }
    [Rva(0x70f7f0)] public bool TryGetTokenCardIndex(uint uid, out int index) { index=-1;if(!m_tokenMap.TryGetValue(uid,out var card))return false;index=Array.IndexOf(m_cards,card);return index!=-1; }
    [Rva(0x70fa80)] public RectTransform _LoadCardEffectPluginIfNot(string name) { throw new NoImpl(0x70fa80); }
    [Rva(0x70ed00)] public bool SpawnCharacterOrToken(uint uid, SharedConsts.Direction direction, Tile tile, bool strict, bool spawnManually, bool freely, bool ignoreAdvancedBuildableMask) { return SpawnCharacterOrToken(FindCard(uid),direction,tile,strict,spawnManually,freely,out _,ignoreAdvancedBuildableMask,false,false,false,false); }
    [Rva(0x70ebc0)] public bool SpawnCharacterOrToken(uint uid, SharedConsts.Direction direction, Tile tile, bool strict, bool spawnManually, bool freely, bool ignoreAdvancedBuildableMask, out Character characterOrToken) { throw new NoImpl(0x70ebc0); }
    [Rva(0x70f440)] public bool SpawnTokenFreely(string key, Character host, SharedConsts.Direction direction, Tile tile, bool strict, bool spawnManually, bool refreshCooldown, out Character charOrToken, bool ignoreAdvancedBuildableMask, bool forceSpawn, bool dontUpdateState) { charOrToken = null;
        if (host == null || host.isToken || host.tokenOrHostUid == 0)
            return false;
        var card = FindCard(host.tokenOrHostUid);
        if (card == null)
            return false;
        if (card.key != key)
        {
            DLog.LogError(string.Concat("SpawnTokenFreely: The card key ", card.key, " is differ from ", key));
            return false;
        }
        bool ok = SpawnCharacterOrToken(card, direction, tile, strict, spawnManually, true, out charOrToken, ignoreAdvancedBuildableMask, forceSpawn, false, false, dontUpdateState);
        if (refreshCooldown && charOrToken != null)
            card.ResetRespawnTime(false);
        return ok; }
    [Rva(0x70ee40)] public bool SpawnCharacterOrToken(Card card, SharedConsts.Direction direction, Tile tile, bool strict, bool spawnManually, bool freely, out Character charOrToken, bool ignoreAdvancedBuildableMask, bool forceSpawn, bool ignoreHostAlive, bool forceReduceRemainingCnt, bool dontUpdateState) { charOrToken=null;m_spawnDetailsTracker.Reset();if(card==null)return false;if(!forceSpawn && !card.CheckBuildable(tile,!freely,spawnManually,ignoreAdvancedBuildableMask))return false;if(!freely && !(strict?card.readyToSpawn:BattleController.instance.IsCostEnough(card.cost,card.playerSide)))return false;if(!card.CheckDrawable(freely) || (card is TokenCard tc && !ignoreHostAlive && !tc.hostIsAlive))return false;charOrToken=card.SpawnPrefab(direction,tile,spawnManually,freely,m_spawnDetailsTracker);if(charOrToken!=null){if(!freely)BattleController.instance.ModifyCost(-card.cost,charOrToken,playerSide,false,false,false,false,false);if(charOrToken.aliveOrDying){card.Draw(freely,forceReduceRemainingCnt,dontUpdateState,true);if(card is CharacterCard && _TryGetToken(card,out var token))token.OnHostSpawned();}var adv=card.advancedBuildState;card.FinishCardBuffsOnSpawned();card.FinishDeckBuffsOnSpawned(adv);OnCardListChanged(card);return true;}if(m_spawnDetailsTracker.isSpawnOperationSucceed){if(m_spawnDetailsTracker.overlapLikeOperationDetail.isOverlapLikeOperation){if(!m_spawnDetailsTracker.overlapLikeOperationDetail.ignoreRespawn)card.Draw(freely,false,false,false);var adv=card.advancedBuildState;card.FinishCardBuffsOnSpawned();card.FinishDeckBuffsOnSpawned(adv);OnCardListChanged(card);}ApplyDeployCostPostDelta(null,playerSide,0,true);if(m_spawnDetailsTracker.overlapLikeOperationDetail.needSetCardStateAfterOverlapLikeOperation)card.state=m_spawnDetailsTracker.overlapLikeOperationDetail.newState;}return m_spawnDetailsTracker.isSpawnOperationSucceed; }
    [Rva(0x70aae0)] public static int ApplyDeployCostPostDelta(Character costSource, PlayerSide side, int pendingCardCost, bool willNotDecreaseIfCurrentLe0) { throw new NoImpl(0x70aae0); }
    [Rva(0x70f940)] public void _DealWithOverlapLike(Card card, bool freely) { throw new NoImpl(0x70f940); }
    [Rva(0x70a3c0)] public bool ActivateHiddenCard(string alias, string hiddenKey, out Card card) { throw new NoImpl(0x70a3c0); }
    [Rva(0x70a1d0)] public bool ActivateHiddenCard(Card card, string hiddenKey) { throw new NoImpl(0x70a1d0); }
    [Rva(0x70bf70)] public bool HideCard(Card card, string hideKey, bool force) { throw new NoImpl(0x70bf70); }
    [Rva(0x70c8d0)] public void OnFixedUpdate(FP deltaTime) { for (int i = 0; i < m_cards.Length; ++i) m_cards[i].OnTick(deltaTime);
        bool sorted = m_shouldSortThisFrame;
        if (sorted) { BattleController.instance.SortDeckRuntime(playerSide, null); m_shouldSortThisFrame = false; }
        if (m_needUpdateDeckAura) {
            foreach (var item in m_deckAuras) if (item.isActive) item.deckAura.OnDirty(this);
            m_needUpdateDeckAura = false;
        } else if (!sorted) return;
        onCardListChanged?.Invoke(m_cards); }
    [Rva(0x70b990)] public Card FindCard(uint uid) { return m_cardMap.TryGetValue(uid,out var card)?card:null; }
    [Rva(0x70b770)] public Card FindCardById(string id) { throw new NoImpl(0x70b770); }
    [Rva(0x70b2e0)] public bool FindAllCardById(string id, List<Card> resultList) { throw new NoImpl(0x70b2e0); }
    [Rva(0x70b550)] public Card FindCardByAlias(string alias) { throw new NoImpl(0x70b550); }
    [Rva(0x70fe20)] public void _PostProcessDeckModifiers(IList<DeckModifier> deckModifiers) { throw new NoImpl(0x70fe20); }
    [Rva(0x70fb90)] public void _PostProcessDeckLikeRuntimeCostModifiers(IList<Card.RuntimeCostModifier> decklikeRuntimeCostModifiers) { throw new NoImpl(0x70fb90); }
    [Rva(0x710430)] public void _PostProcessDeckRuntimeMiscModifiers(IList<Card.MiscSettingModifier> deckMiscModifiers) { throw new NoImpl(0x710430); }
    [Rva(0x7106b0)] public bool _TryGetToken(Card card, out TokenCard token) { if(card is CharacterCard && card.data.tokenOrHostUniqueId!=0 && m_tokenMap.TryGetValue(card.data.tokenOrHostUniqueId,out token))return true;token=null;return false; }
    [Rva(0x70c800)] public void OnDeckSorted() { m_needUpdateDeckAura=true;onCardListChanged?.Invoke(m_cards); }
    [Rva(0x70c420)] public void OnCardListChanged(Card newCard) { if(newCard!=null)BattleController.instance.gameMode.OnCardListChanged(newCard);onCardListChanged?.Invoke(m_cards); }
    [Rva(0x70c190)] public void OnCardCostChanged(Card card) { onCardCostChanged?.Invoke(card); if (m_shouldSortDeckAfterCostChange) m_shouldSortThisFrame = true; }
    [Rva(0x70c6d0)] public void OnCardRecycle(Card card) { m_needUpdateDeckAura=true;if(m_shouldSortDeckAfterCostChange)m_shouldSortThisFrame=true; }
    [Rva(0x70c2c0)] public void OnCardEffectChanged(Card card) { onCardEffectChanged?.Invoke(card); }
    [Rva(0x70c100)] public void OnCardAppearanceChangedE(Card card) { throw new NoImpl(0x70c100); }
    [Rva(0x70c230)] public void OnCardDrawn(Card card) { foreach (var b in m_managedCardBuffController.m_comboDrawCardBuffs) b.OnCardDrawn(card); }
    [Rva(0x70cc20)] public void OnPlayCardAnim(Card card, string animName) { onPlayCardAnim?.Invoke(card, animName); }
    [Rva(0x70c750)] public void OnCardSpawn(GridPosition pos, SharedConsts.Direction dir, Card card) { onCardSpawn?.Invoke(pos,dir,card); }
    [Rva(0x70c350)] public void OnCardGetOffHand(Card card) { throw new NoImpl(0x70c350); }
    [Rva(0x70c600)] public void OnCardPutInHand(Card card) { throw new NoImpl(0x70c600); }
    [Rva(0x70ccd0)] public void OnReset() { throw new NoImpl(0x70ccd0); }
    [Rva(0x70afe0)] public int Compare(Card lhs, Card rhs) { if(lhs.cost!=rhs.cost)return lhs.cost.CompareTo(rhs.cost);int p=(int)lhs.m_data.profession,q=(int)rhs.m_data.profession;bool a=(p&0x27f)==p,b=(q&0x27f)==q;return a==b?0:(a?-1:1); }
    [Rva(0x70a480)] public void AddDeckAura(IDeckAura aura) {
        if (aura == null || m_isInDeckAuraLock)
            return;
        m_isInDeckAuraLock = true;
        m_shouldSortDeckAfterCostChange = false;
        m_deckAuras ??= new List<DeckAruaWrapper>();
        m_deckAuras.Add(new DeckAruaWrapper(aura));
        using (GenericHashSetPool<string>.Get(out var active))
        {
            m_deckAuras.Sort(this);
            foreach (var entry in m_deckAuras)
            {
                if (active.Contains(entry.overrideId))
                {
                    if (entry.isActive)
                    {
                        entry.deckAura.OnDisable(this);
                        entry.isActive = false;
                    }
                }
                else if (!entry.isActive)
                {
                    entry.deckAura.OnEnable(this);
                    entry.isActive = true;
                }
                active.Add(entry.overrideId);
                if (entry.isActive)
                    m_shouldSortDeckAfterCostChange = true;
            }
            m_isInDeckAuraLock = false;
        }
    }
    [Rva(0x70e550)] public void RemoveDeckAura(IDeckAura aura) { throw new NoImpl(0x70e550); }
    [Rva(0x70aea0)] public int Compare(DeckAruaWrapper x, DeckAruaWrapper y) { throw new NoImpl(0x70aea0); }
    [Rva(0x70f730)] public bool TryGetOverrideRawCostData(uint cardUid, out int overrideCost) { throw new NoImpl(0x70f730); }
    [Rva(0x70a950)] public void AddRawCostOverrider(string buffKey, DeckRawCostOverrideData overriders) { { if (m_rawCostOverrideManager == null || string.IsNullOrEmpty(m_rawCostOverrideManager.deckRawCostOverriderKey)) m_rawCostOverrideManager.Apply(buffKey, overriders); } }
    [Rva(0x70c050)] public bool IsAttachedFrame() { throw new NoImpl(0x70c050); }
    [Rva(0x70e870)] public void RemoveRawCostOverriderDataByCardUid(uint cardUid) { { if (m_rawCostOverrideManager != null && m_rawCostOverrideManager.RemoveRawCostOverriderDataByCardUid(cardUid) && m_shouldSortDeckAfterCostChange) m_shouldSortThisFrame = true; } }
    [Rva(0x70acf0)] public void ClearRawCost() { throw new NoImpl(0x70acf0); }
    [Rva(0x70aa60)] public bool AllowOverrideRawCost() { return m_rawCostOverrideManager==null || string.IsNullOrEmpty(m_rawCostOverrideManager.deckRawCostOverriderKey); }
    protected Deck() { } // Placeholder: for subclasses and for loading snapshots

    public partial class DeckAruaWrapper
    {
        public IDeckAura deckAura;
        public bool isActive;

        public string overrideId
        {
            [Rva(0x70a020)] get { return deckAura.key; }
        }
        public int priority
        {
            [Rva(0x70a140)] get { throw new NoImpl(0x70a140); }
        }
        [Rva(0x709fa0)] public DeckAruaWrapper(IDeckAura aura) { deckAura=aura;isActive=false; }
        protected DeckAruaWrapper() { } // Placeholder: for subclasses and for loading snapshots
    }

    public abstract partial class Card
    {
        public Deck m_deck;
        public int m_remainingCnt;
        public BattleCharacterData m_data;
        public BattleCharacterData m_dataToShow;
        public PeriodicTimer m_respawnTimer;
        public bool m_fallbackHiddenInternal;
        public EnableStateWithKey m_hiddenBy;
        public bool m_originOccupiedRemainingCharacterCnt;
        public BuildCondition m_originBuildableCondition;
        public bool m_dontOccupyDeployCnt;
        public bool m_dontOccupyMaxDeployCnt;
        public AdditionalBuildCondition m_additionalBuildCondition;
        public BuildCondition m_buildCondition;
        public bool m_isSkillRangeToggled;
        public bool m_isExcludedFromBattle;
        public DeckBuffContainer m_deckBuffContainer;
        public List<CardBuff> m_cardBuffs;
        public List<CardBuff> m_timeLimitedCardBuffs;
        public short[] m_cardEffectTypeCounter;
        public int m_respawnCostMultCnt;
        public bool m_addRespawnCostMultCnt;
        public FP m_respawnCostMaxMultiplier;
        public FP m_respawnCostMultiplier;
        public int m_queuedRespawnCnt;
        public ListSet<RuntimeCostModifier> m_runtimeCostModifiers;
        public ListSet<RuntimeRespawnTimeModifier> m_runtimeRespawnTimeModifiers;
        public List<ICardModifier> m_cardModifiers;
        public List<Torappu.Battle.UI.UICardEffectHolder.CardEffectPlugin> m_cardEffectPlugins;
        public Dictionary<CardBuff, string> m_cardEffectPluginsInCardBuff;
        public Dictionary<string, RectTransform> m_runTimeCardEffectPlugins;
        public const int CARD_EFFECT_NUM = 15;
        public const string IGNITE_CARD_EFFECT_PLUGIN = "plugin_act55side_ignite";
        public FP m_respawnCostMaxMultiplierOffset;
        public int m_costDelta;
        public FP m_rawCostScale;
        public FP m_newRespawnTimePeriod;
        public bool m_notValidToBuildByCardBuff;
        public bool m_respawnDisabled;
        public bool m_respawnTimerStopped;
        public bool ignoreRespawningState;

        public ComboState comboState { get; set; }
        public bool comboStateNotChanged { get; set; }
        public AdvancedCardBuildState advancedBuildState { get; set; }
        public State state { get; set; }
        public uint uniqueId
        {
            [Rva(0x705c80)] get { return m_data==null?0:m_data.uniqueId; }
        }
        public abstract bool isInfinity { get; }
        public abstract bool isFull { get; }
        public virtual bool ignoreExcludeFromBattle
        {
            [Rva(0x704370)] get { return false; }
        }
        public virtual bool notShowInDeck
        {
            [Rva(0x704dc0)] get { return false; }
        }
        public virtual bool asRewardCardInLegionMode
        {
            [Rva(0x703c90)] get { return false; }
        }
        public int remainingCnt
        {
            [Rva(0x705710)] get { return isInfinity ? 1 : m_remainingCnt; }
        }
        public bool isPredefined
        {
            [Rva(0x704a90)] get { throw new NoImpl(0x704a90); }
        }
        public bool isSkillRangeToggled
        {
            [Rva(0x704cf0)] get { return m_isSkillRangeToggled; }
            [Rva(0x705f50)] set { m_isSkillRangeToggled = value; }
        }
        public List<Torappu.Battle.UI.UICardEffectHolder.CardEffectPlugin> cardEffectPlugins
        {
            [Rva(0x703ef0)] get { return m_cardEffectPlugins; }
        }
        public bool respawnValid
        {
            [Rva(0x705ab0)] get { throw new NoImpl(0x705ab0); }
        }
        public FP respawnProgress
        {
            [Rva(0x705880)] get { throw new NoImpl(0x705880); }
        }
        public FP respawnRemainingTime
        {
            [Rva(0x7059b0)] get { throw new NoImpl(0x7059b0); }
        }
        public BattleCharacterData data
        {
            [Rva(0x704150)] get { return m_data; }
        }
        public BattleCharacterData dataToShow
        {
            [Rva(0x7040e0)] get { throw new NoImpl(0x7040e0); }
        }
        public bool isMockAppearance
        {
            [Rva(0x704a30)] get { return m_dataToShow != null; }
        }
        public BuildCondition buildCondition
        {
            [Rva(0x703d50)] get { throw new NoImpl(0x703d50); }
        }
        public PlayerSide playerSide
        {
            [Rva(0x704fa0)] get { return m_deck==null ? PlayerSide.DEFAULT : m_deck.playerSide; }
        }
        public virtual int rawCost
        {
            [Rva(0x705120)] get { throw new NoImpl(0x705120); }
        }
        public FP respawnCostMaxMultiplier
        {
            [Rva(0x7057a0)] get { throw new NoImpl(0x7057a0); }
        }
        public int rawCostData
        {
            [Rva(0x705010)] get { throw new NoImpl(0x705010); }
        }
        public virtual int cost
        {
            [Rva(0x704010)] get { throw new NoImpl(0x704010); }
        }
        public string key
        {
            [Rva(0x704d50)] get { return m_data.id; }
        }
        public EvolvePhase evolvePhase
        {
            [Rva(0x704300)] get { throw new NoImpl(0x704300); }
        }
        public abstract CardPolicy cardPolicy { get; }
        public virtual bool isHidden
        {
            [Rva(0x704720)] get { return (Torappu.Config.RemoteConfig.instance.enableBattleDeckHiddenReason ? m_hiddenBy.IsEnable() : m_fallbackHiddenInternal) || isHiddenByCardState; }
        }
        public virtual bool isHiddenExcludeInternal
        {
            [Rva(0x7045b0)] get { throw new NoImpl(0x7045b0); }
        }
        public virtual bool isHiddenByCardState
        {
            [Rva(0x7044e0)] get { return remainingCnt==0 || state==State.NONE || state==State.USING; }
        }
        public bool isAvailable
        {
            [Rva(0x7043d0)] get { return !isHidden && (state==State.READY || state==State.QUEUING || (ignoreRespawningState && state==State.RESPAWNING)) && (!m_isExcludedFromBattle || ignoreExcludeFromBattle) && !m_notValidToBuildByCardBuff; }
        }
        public virtual bool isShowInCardList
        {
            [Rva(0x704b00)] get { return !isHidden && !notShowInDeck; }
        }
        public bool isInHand
        {
            [Rva(0x704840)] get { if(isHidden || state!=State.READY && state!=State.QUEUING && (int)state!=3)return false;return !m_isExcludedFromBattle || ignoreExcludeFromBattle; }
        }
        public bool isShow
        {
            [Rva(0x704ba0)] get { throw new NoImpl(0x704ba0); }
        }
        public virtual bool readyToSpawn
        {
            [Rva(0x7055e0)] get { return isAvailable && BattleController.instance.IsCostEnough(cost,playerSide) && BattleController.instance.gameMode.CheckCardReadyToSpawn(this); }
        }
        public virtual bool readyToSpawnWithoutCheckCost
        {
            [Rva(0x705530)] get { throw new NoImpl(0x705530); }
        }
        public virtual bool isMaxDeployed
        {
            [Rva(0x7049d0)] get { return false; }
        }
        public bool occupiedRemainingCharacterCnt
        {
            [Rva(0x704e20)] get { return m_originOccupiedRemainingCharacterCnt && !m_dontOccupyDeployCnt; }
        }
        public bool dontOccupyDeployCnt
        {
            [Rva(0x704240)] get { return m_dontOccupyDeployCnt; }
        }
        public bool dontOccupyMaxDeployCnt
        {
            [Rva(0x7042a0)] get { return m_dontOccupyMaxDeployCnt; }
        }
        public bool overflowOccupiedCnt
        {
            [Rva(0x704e90)] get { return occupiedRemainingCharacterCnt && BattleController.instance.GetRemainingAvailableCharacterCnt(playerSide) < 1; }
        }
        public AdditionalBuildCondition additionalBuildCondition
        {
            [Rva(0x703ba0)] get { return m_additionalBuildCondition; }
            [Rva(0x705cf0)] set { throw new NoImpl(0x705cf0); }
        }
        public SkillData skill
        {
            [Rva(0x705b70)] get { throw new NoImpl(0x705b70); }
        }
        public bool isHiddenInternal
        {
            [Rva(0x704680)] get { throw new NoImpl(0x704680); }
        }
        public ValueTuple<List<DeckBuff>, List<Blackboard>> deckBuffOnBorn
        {
            [Rva(0x7041b0)] get { return m_deckBuffContainer.GetDeckBuffDatasOnBorn(); }
        }
        public abstract int initialCnt { get; }
        [Rva(0x701220)] public void UpdateDeckAttributeData(AttributesCalculator.Input input) { throw new NoImpl(0x701220); }
        [Rva(0x703430)] public Card(BattleCharacterData data, Deck deck) { throw new NoImpl(0x703430); }
        [Rva(0x6fe300)] public virtual void Init(IList<DeckModifier> deckModifiers) { throw new NoImpl(0x6fe300); }
        public abstract bool TouchPrefab(Action<Character> cb);
        [Rva(0x700680)] public void SetHidden(bool value, string hiddenKey) { throw new NoImpl(0x700680); }
        [Rva(0x700730)] public Character SpawnPrefab(SharedConsts.Direction direction, Tile tile, bool spawnManually, bool freelyFromDeck, SpawnDetailsTracker spawnDetailsTracker) { var inst=SpawnInternal(direction,tile,spawnManually,freelyFromDeck,spawnDetailsTracker); if(inst!=null)OnSpawned(inst,direction,tile.gridPosition,spawnManually); else {if(!spawnDetailsTracker.isSpawnOperationSucceed)return inst;var pos=tile.gridPosition;if(spawnManually)BattleController.instance.logger.LogManualSpawn(m_data,direction,pos,true);}m_deck.OnCardSpawn(tile.gridPosition,direction,this);return inst; }
        public abstract Character CreateDummy(AdditionalBuildCondition additionalBuildCondition, bool useOutline);
        [Rva(0x6fc230)] public virtual bool CheckBuildable(Tile tile, bool checkHost, bool spawnManually, bool ignoreAdvancedBuildableMask) { m_buildCondition=m_originBuildableCondition.Combine(m_additionalBuildCondition);var cond=m_buildCondition;var src=data;bool overflow=m_originOccupiedRemainingCharacterCnt && !m_dontOccupyDeployCnt && BattleController.instance.GetRemainingAvailableCharacterCnt(playerSide)<=0;return cond.CheckBuildable(tile,src,checkHost,spawnManually,overflow,playerSide,ignoreAdvancedBuildableMask); }
        [Rva(0x6fc600)] public bool CheckDrawable(bool freely) { return isAvailable || freely; }
        [Rva(0x6fd610)] public bool Draw(bool freely, bool forceReduceRemainingCnt, bool dontUpdateState, bool forceDraw) { if(!forceDraw && !CheckDrawable(freely))return false;if(!isInfinity && (!freely || forceReduceRemainingCnt))m_remainingCnt--;if(!dontUpdateState){switch(cardPolicy){case CardPolicy.UNIQUE: state=State.USING;break;case CardPolicy.QUEUED: if(m_queuedRespawnCnt>=1 && m_queuedRespawnCnt>=m_remainingCnt)state=State.RESPAWNING;break;default:m_respawnTimer.Reset(m_newRespawnTimePeriod,true);state=State.RESPAWNING;break;}}m_deck.OnCardDrawn(this);return true; }
        [Rva(0x6ffa10)] public virtual void Recharge(int cnt, RechargeTiming timing, bool refreshRemainingCnt) { if(!isInfinity)m_remainingCnt=refreshRemainingCnt?cnt:m_remainingCnt+cnt;if((int)cardPolicy==2 && (int)timing==1)m_queuedRespawnCnt=MathUtil.Min(m_queuedRespawnCnt+cnt,m_remainingCnt); }
        [Rva(0x700490)] public void ResetRespawnTime(bool waitFirstPeriod) { throw new NoImpl(0x700490); }
        [Rva(0x6ffd60)] public void RefreshRespawnTimerUsingCurrentPeriod(bool keepPastTime, bool waitFirstPeriod) { throw new NoImpl(0x6ffd60); }
        [Rva(0x700320)] public void ResetRespawnTimeUseItsNewRespawnTimePeriod(bool waitFirstPeriod) { throw new NoImpl(0x700320); }
        [Rva(0x700240)] public void ResetRespawnProgress(FP progress) { throw new NoImpl(0x700240); }
        [Rva(0x6fe900)] public virtual void OnRecycle() { if((int)cardPolicy==1 && state==State.USING){state=State.RESPAWNING;m_respawnTimer.Reset(m_newRespawnTimePeriod,true);m_respawnCostMultCnt+=m_addRespawnCostMultCnt?1:0;}else if((int)cardPolicy==2){if((int)state==4 || m_remainingCnt<=m_queuedRespawnCnt){if(state!=State.RESPAWNING && m_queuedRespawnCnt>=m_remainingCnt){m_respawnTimer.Reset(m_newRespawnTimePeriod,true);state=State.RESPAWNING;}}else{m_respawnTimer.Reset(m_newRespawnTimePeriod,true);state=(State)4;}}m_deck.OnCardRecycle(this); }
        [Rva(0x6ff900)] public void ProcessDeckModifier(DeckModifier modifier) { throw new NoImpl(0x6ff900); }
        [Rva(0x702930)] public void _UpdateCardBuff() { throw new NoImpl(0x702930); }
        [Rva(0x6fbf90)] public void AddDeckBuff(DeckBuff deckBuff, Blackboard nullableBlackboard) { m_deckBuffContainer.AddDeckBuff(deckBuff,nullableBlackboard); }
        [Rva(0x6fbe90)] public void AddDeckBuffWithKey(DeckBuff deckBuff, Blackboard nullableBlackboard, string buffKey) { m_deckBuffContainer.AddDeckBuffWithKey(deckBuff,nullableBlackboard,buffKey); }
        [Rva(0x6fcc20)] public bool ContainsDeckBuff(string buffKey) { return m_deckBuffContainer.ContainsDeckBuff(buffKey); }
        [Rva(0x6fe270)] public int GetDeckBuffCountByBuffKey(string buffKey) { throw new NoImpl(0x6fe270); }
        [Rva(0x6fdfc0)] public void FinishDeckBuffByKey(string buffKey) { m_deckBuffContainer.FinishDeckBuffByKey(buffKey); }
        [Rva(0x6fe050)] public void FinishDeckBuffsOnSpawned(AdvancedCardBuildState state) { m_deckBuffContainer.FinishDeckBuffsOnSpawned(state); }
        [Rva(0x7017f0)] public void _OnDeckBuffAdded(DeckBuffWrapper deckBuff) { _UpdateCardEffectType(deckBuff.data.cardEffectType,false);if(!string.IsNullOrEmpty(deckBuff.data.cardAnimWhenDeckbuffAdd))m_deck.onPlayCardAnim?.Invoke(this,deckBuff.data.cardAnimWhenDeckbuffAdd); }
        [Rva(0x703200)] public void _UpdateCardEffectType(CardEffectType effectType, bool isRemove) { if((int)effectType==15)return;if(isRemove)m_cardEffectTypeCounter[(int)effectType]--;else m_cardEffectTypeCounter[(int)effectType]++;if((int)effectType==14){if(m_cardEffectTypeCounter[(int)effectType]>0)AddCardBuffEffectPluginIfNot("plugin_act55side_ignite");else RemoveCardBuffEffectPlugin("plugin_act55side_ignite");}m_deck.onCardEffectChanged?.Invoke(this); }
        [Rva(0x701780)] public static string _GetCardEffectTypePluginName(CardEffectType effectType) { throw new NoImpl(0x701780); }
        [Rva(0x7023d0)] public void _RefreshCardEffectTypePlugin(CardEffectType effectType) { throw new NoImpl(0x7023d0); }
        [Rva(0x6fc680)] public bool CheckEffectType(CardEffectType effectType) { throw new NoImpl(0x6fc680); }
        [Rva(0x6fcef0)] public CardBuff CreateCardBuff(string key, CardBuff.LifeType lifeType, string cardAnimOnPlay, CardBuffModifier[] modifiers) { throw new NoImpl(0x6fcef0); }
        [Rva(0x6fccb0)] public CardBuff CreateCardBuffByBuff(Buff sourceBuff, CardBuff.LifeType lifeType, string key, string cardAnimOnPlay, CardBuffModifier[] modifiers) { var buff=new CardBuff(sourceBuff,lifeType,key,cardAnimOnPlay,modifiers);AddCardBuff(buff);return buff; }
        [Rva(0x6fcdd0)] public CardBuff CreateCardBuffByCard(Card sourceCard, CardBuff.LifeType lifeType, string key, string cardAnimOnPlay, CardBuffModifier[] modifiers) { { var b = new CardBuff(sourceCard, lifeType, key, cardAnimOnPlay, modifiers); AddCardBuff(b); return b; } }
        [Rva(0x6fbd70)] public void AddCardBuff(CardBuff cardBuff) { throw new NoImpl(0x6fbd70); }
        [Rva(0x7000f0)] public void RemoveCardBuff(CardBuff cardBuff) { m_cardBuffs.Remove(cardBuff);if((int)cardBuff.lifeType==6)m_timeLimitedCardBuffs.Remove(cardBuff);if(!m_cardEffectPluginsInCardBuff.TryGetValue(cardBuff,out var p))return;m_cardEffectPluginsInCardBuff.Remove(cardBuff);RemoveCardBuffEffectPlugin(p); }
        [Rva(0x6ffeb0)] public void RemoveCardBuffByKey(string key) { for(int i=m_cardBuffs.Count-1;i>=0;i--)if(string.Equals(m_cardBuffs[i].key,key))RemoveCardBuff(m_cardBuffs[i]); }
        [Rva(0x6fcaa0)] public bool ContainsCardBuff(string key) { foreach(var b in m_cardBuffs)if(string.Equals(b.key,key))return true;return false; }
        [Rva(0x6fc8f0)] public bool ContainsCardBuffFromSpecificSource(string key, uint sourceUid) { foreach(var b in m_cardBuffs)if(string.Equals(b.key,key) && b.sourceCardUid==sourceUid)return true;return false; }
        [Rva(0x6fdb20)] public void FinishCardBuffByOwner(Buff owner) { if (m_cardBuffs == null || m_cardBuffs.Count == 0) return; for (int i = m_cardBuffs.Count - 1; i >= 0; i--) if (m_cardBuffs[i].owner == owner) RemoveCardBuff(m_cardBuffs[i]); _UpdateCardBuff(); }
        [Rva(0x6fd9c0)] public void FinishCardBuffByKey(string key) { if(m_cardBuffs==null || m_cardBuffs.Count==0)return;for(int i=m_cardBuffs.Count-1;i>=0;i--)if(string.Equals(m_cardBuffs[i].key,key))RemoveCardBuff(m_cardBuffs[i]);_UpdateCardBuff(); }
        [Rva(0x6fd800)] public void FinishCardBuffByCard(Card sourceCard) { throw new NoImpl(0x6fd800); }
        [Rva(0x6fdc70)] public void FinishCardBuffsOnSpawned() {
        if (m_cardBuffs == null || m_cardBuffs.Count == 0)
            return;
        for (int index = m_cardBuffs.Count - 1; index >= 0; --index)
        {
            switch (m_cardBuffs[index].lifeType)
            {
                case CardBuff.LifeType.UNTIL_NEXT_SPAWN:
                    RemoveCardBuff(m_cardBuffs[index]);
                    break;
                case CardBuff.LifeType.UNTIL_NEXT_SPAWN_SYNC_WITH_BUFF:
                    if (m_cardBuffs[index].owner == null)
                    {
                        RemoveCardBuff(m_cardBuffs[index]);
                        DLog.LogError("CardBuff with LifeType.UNTIL_NEXT_SPAWN_SYNC_WITH_BUFF should have valid source buff when finished");
                    }
                    else
                        m_cardBuffs[index].owner.DecStackCntOrMarkFinish(true, false, 1);
                    break;
                case CardBuff.LifeType.UNTIL_NEXT_SPAWN_DECK_TRIGGER_ONCE:
                    var closure = new __c__DisplayClass206_0 { cardBuffKey = m_cardBuffs[index].key };
                    BattleController.instance.ForeachCard(PlayerSide.DEFAULT, new Action<Card[]>(closure._FinishCardBuffsOnSpawned_b__0));
                    break;
            }
        }
        _UpdateCardBuff();
    }
        [Rva(0x6fc710)] public bool CheckExtraBuildableCondiFromCardBuff(object param, int mask) { bool ok=true;if(m_cardBuffs!=null && m_cardBuffs.Count>0)foreach(var b in m_cardBuffs)if(b!=null && b.HasExtraBuildableChecker(mask))ok&=b.CheckExtraBuildableFromCardBuff(param);return ok; }
        [Rva(0x6feec0)] public virtual void OnSpawned(Character inst, SharedConsts.Direction direction, GridPosition gridPos, bool spawnManually) { var logger=BattleController.instance.logger;if(spawnManually)logger.LogManualSpawn(data,direction,gridPos,false);else logger.LogExtraBattleInfoCharacterNotMannuallySpawn(inst.characterId);BattleController.instance.gameMode.OnCardSpawned(this,spawnManually); }
        [Rva(0x6fed80)] public void OnSpawnOperationSucceed(Character inst, SharedConsts.Direction direction, GridPosition gridPos, bool spawnManually) { throw new NoImpl(0x6fed80); }
        [Rva(0x6fe7a0)] public void OnCardPutInHand() { throw new NoImpl(0x6fe7a0); }
        [Rva(0x6fe730)] public void OnCardGetOffHand() { throw new NoImpl(0x6fe730); }
        [Rva(0x7016b0)] public void _ApplyAttributeModifier(Attributes.IAttributesModifier modifier, bool isApply) { throw new NoImpl(0x7016b0); }
        [Rva(0x7014f0)] public void _AffectDeckBuff(DeckBuffWrapper deckBuff) { throw new NoImpl(0x7014f0); }
        [Rva(0x6fe0e0)] public int GetCardBuffStackCount(string stackKey) { int n=0;foreach(var b in m_cardBuffs)if(string.Equals(b.stackKey,stackKey))n++;return n; }
        [Rva(0x6fe5e0)] public void MockAppearance(BattleCharacterData dataToShow) { throw new NoImpl(0x6fe5e0); }
        [Rva(0x6fe690)] public void ModifyRespawnParameters(int respawnCostMultCnt, FP respawnCostMultiplier, FP respawnCostMaxMultiplier) { throw new NoImpl(0x6fe690); }
        [Rva(0x6fe810)] public virtual void OnFetchDataFromPrefab(Character character) { throw new NoImpl(0x6fe810); }
        [Rva(0x6fc1b0)] public void ChangeStateManually(State newState) { state = newState; }
        [Rva(0x6fc070)] public void BindCardBuffWithEffectPlugin(CardBuff cardBuff, string pluginName) { throw new NoImpl(0x6fc070); }
        [Rva(0x6fbae0)] public RectTransform AddCardBuffEffectPluginIfNot(string pluginName) { throw new NoImpl(0x6fbae0); }
        [Rva(0x6fffd0)] public bool RemoveCardBuffEffectPlugin(string pluginName) { throw new NoImpl(0x6fffd0); }
        [Rva(0x6ffb30)] public void RefreshEffectPluginParent(Transform parent) { throw new NoImpl(0x6ffb30); }
        [Rva(0x6ff1c0)] public void OnTick(FP deltaTime) {
        if (state == State.RESPAWNING || state == State.QUEUING)
        {
            if (m_respawnDisabled)
                m_respawnTimer.MarkInvalid();
            else if (!m_respawnTimerStopped && m_respawnTimer.Update(deltaTime))
            {
                if (cardPolicy == CardPolicy.QUEUED && m_queuedRespawnCnt > 0 && --m_queuedRespawnCnt > 0)
                {
                    m_respawnTimer.Reset(m_newRespawnTimePeriod, true);
                    state = State.QUEUING;
                }
                else
                    state = State.READY;
            }
        }
        bool changed = false;
        for (int i = (m_timeLimitedCardBuffs?.Count ?? 0) - 1; i >= 0; --i)
        {
            if (m_timeLimitedCardBuffs[i].OnTick(deltaTime))
            {
                RemoveCardBuff(m_timeLimitedCardBuffs[i]);
                changed = true;
            }
        }
        if (changed)
            _UpdateCardBuff();
        foreach (var modifier in m_cardModifiers)
            modifier.OnTick(this, deltaTime);
        foreach (var plugin in m_cardEffectPlugins)
            plugin.OnTick(deltaTime);
        foreach (var entry in m_runTimeCardEffectPlugins)
            GameObjectUtil.SetActiveIfNecessary(entry.Value.gameObject, !isHidden);
    }
        public abstract Character SpawnInternal(SharedConsts.Direction direction, Tile tile, bool spawnManually, bool freelyFromDeck, SpawnDetailsTracker spawnDetailsTracker);
        [Rva(0x6fcff0)] public void DealDummyTalent(BasicTalent talent, IList<DeckModifier> deckModifiers, IList<RuntimeCostModifier> runtimeCostModifiers, IList<MiscSettingModifier> miscModifier) { throw new NoImpl(0x6fcff0); }
        [Rva(0x702290)] public void _PreprocessRunes(Character character) { throw new NoImpl(0x702290); }
        [Rva(0x701b90)] public void _PreprocessCharCost(IList<DeckModifier> deckModifiers) { throw new NoImpl(0x701b90); }
        [Rva(0x701e00)] public void _PreprocessDeckBuffs(Character character, IList<DeckModifier> deckModifiers) { throw new NoImpl(0x701e00); }
        [Rva(0x7018a0)] public static void _PostCheckCntBalanced(Character character, List<DeckBuff> deckBuffList, List<Blackboard> blackboardList) { throw new NoImpl(0x7018a0); }
        [Rva(0x700610)] public void SetExcludeFromBattle(bool isExcluded) { m_isExcludedFromBattle = isExcluded; }
        [Rva(0x6fec20)] public virtual void OnReset() { throw new NoImpl(0x6fec20); }
        [Rva(0x702550)] public void _ResetData() { throw new NoImpl(0x702550); }
        [Rva(0x700a30)] public void _UpdateDeckAttributeData_b__166_0(Character character) { throw new NoImpl(0x700a30); }
        protected Card() { } // Placeholder: for subclasses and for loading snapshots

        public partial class DeckBuffContainer
        {
            public static PriorityQueue<DeckBuffWrapper> s_deckBuffsByPriority;
            public List<DeckBuffWrapper> m_deckBuffs;
            public Card m_card;
            public Torappu.ObjectPool.ObjectPool<DeckBuffWrapper> m_pool;

            public Torappu.ObjectPool.ObjectPool<DeckBuffWrapper> pool
            {
                [Rva(0x71c480)] get { if(m_pool==null && BattleController.hasInstance)m_pool=BattleController.instance.deckBuffPool;return m_pool; }
            }
            [Rva(0x71b1d0)] public void Init(Card card) { m_card = card; }
            [Rva(0x71b6c0)] public void Reset() { throw new NoImpl(0x71b6c0); }
            [Rva(0x71ae60)] public ValueTuple<List<DeckBuff>, List<Blackboard>> GetDeckBuffDatasOnBorn() { if(m_deckBuffs==null || m_deckBuffs.Count==0)return (null,null);var defs=new List<DeckBuff>();var bbs=new List<Blackboard>();for(int i=0;i<m_deckBuffs.Count;i++){var wrapper=m_deckBuffs[i];defs.Add(wrapper.data);bbs.Add(wrapper.blackboard);}return (defs,bbs); }
            [Rva(0x71a200)] public void AddRange(IList<DeckBuff> deckBuffList, IList<Blackboard> blackboardList) { throw new NoImpl(0x71a200); }
            [Rva(0x71a070)] public void AddDeckBuff(DeckBuff deckBuff, Blackboard blackboard) {
        var wrapper = pool.Allocate();
        wrapper.Init(deckBuff, blackboard);
        m_deckBuffs.Add(wrapper);
        _DoUpdateAttributeModifier(wrapper, true);
        m_card._OnDeckBuffAdded(wrapper);
    }
            [Rva(0x719ed0)] public void AddDeckBuffWithKey(DeckBuff deckBuff, Blackboard blackboard, string overrideBuffKey) {
        var wrapper = pool.Allocate();
        wrapper.Init(deckBuff, blackboard);
        wrapper.overrideBuffKey = overrideBuffKey;
        m_deckBuffs.Add(wrapper);
        _DoUpdateAttributeModifier(wrapper, true);
        m_card._OnDeckBuffAdded(wrapper);
    }
            [Rva(0x71ab40)] public int GetDeckBuffCountByBuffKey(string buffKey) { throw new NoImpl(0x71ab40); }
            [Rva(0x71a850)] public void FinishDeckBuffByKey(string key) { for(int i=(m_deckBuffs?.Count??0)-1;i>=0;i--){var w=m_deckBuffs[i];if(w.data.buff!=null && string.Equals(w.buffKey,key))_RemoveDeckBuff(i);} }
            [Rva(0x71aa10)] public void FinishDeckBuffsOnSpawned(AdvancedCardBuildState state) { if(m_deckBuffs==null || m_deckBuffs.Count==0)return;for(int i=m_deckBuffs.Count-1;i>=0;i--){var d=m_deckBuffs[i];if((!d.data.ignoreSpecialBuild || ((int)state & 1)==0) && d.lifeType==DeckBuffLifeType.UNTIL_NEXT_SPAWN)_RemoveDeckBuff(i);} }
            [Rva(0x71a6a0)] public bool ContainsDeckBuff(string key) { for(int i=(m_deckBuffs?.Count??0)-1;i>=0;i--){var w=m_deckBuffs[i];if(w.data.buff!=null && string.Equals(w.buffKey,key))return true;}return false; }
            [Rva(0x71b5a0)] public void PreprocessDeckBuffsCardEffectType() { throw new NoImpl(0x71b5a0); }
            [Rva(0x71b400)] public void OnCardPutInHand() { throw new NoImpl(0x71b400); }
            [Rva(0x71b260)] public void OnCardGetOffHand() { throw new NoImpl(0x71b260); }
            [Rva(0x71c1b0)] public void _RemoveDeckBuff(int index) {
        if (m_deckBuffs == null || index < 0 || index >= m_deckBuffs.Count)
            return;
        var wrapper = m_deckBuffs[index];
        if (wrapper.data.buff != null && m_card != null)
            m_card._UpdateCardEffectType(wrapper.data.cardEffectType, true);
        _DoUpdateAttributeModifier(wrapper, false);
        m_deckBuffs.RemoveAt(index);
        pool?.Recycle(wrapper);
    }
            [Rva(0x71b7e0)] public void _DoUpdateAttributeModifier(DeckBuffWrapper wrapper, bool isAdd) {
        if (m_card == null || wrapper == null || wrapper.buff == null || !wrapper.checkAffectInDeckAndDummy)
            return;
        if (!m_deckBuffs.Contains(wrapper))
        {
            DLog.LogError(LogChannel.BATTLE, string.Concat("DeckBuffContainer._DoUpdateAttributeModifier: Wrapper ",
                wrapper.buffKey, " is not in the deck buffs list."));
            return;
        }
        switch (wrapper.buff.overrideType)
        {
            case BuffData.OverrideType.STACK:
                DeckBuffWrapper first = null;
                int count = 0;
                foreach (var entry in m_deckBuffs)
                {
                    if (entry.buffKey != wrapper.buffKey)
                        continue;
                    count++;
                    first ??= entry;
                }
                int oldCount = isAdd ? count - 1 : count;
                int max = first.blackboard == null ? 0 : first.blackboard.GetIntOrDefault("max_stack_cnt", 1, false);
                int newCount = MathUtil.Clamp(oldCount + (isAdd ? 1 : -1), 0, max);
                if (oldCount > 0)
                    m_card._ApplyAttributeModifier(first, false);
                first.stackCnt = newCount;
                if (newCount > 0)
                    m_card._ApplyAttributeModifier(first, true);
                return;
            case BuffData.OverrideType.UNIQUE:
                m_card._ApplyAttributeModifier(wrapper, isAdd);
                return;
            case BuffData.OverrideType.DEFAULT:
            case BuffData.OverrideType.EXTEND:
            case BuffData.OverrideType.EXTEND_TIME:
                break;
            default:
                return;
        }
        foreach (var entry in m_deckBuffs)
        {
            if (entry.buffKey != wrapper.buffKey || wrapper.instanceUid == entry.instanceUid)
                continue;
            if (entry.overrideType != wrapper.overrideType)
                throw new InvalidOperationException(string.Format(
                    "DeckBuffContainer._DoUpdateAttributeModifier: Cannot add a deck buff with key {0} because it has a different override type ({1}) than the existing one ({2}).",
                    wrapper.buffKey, wrapper.overrideType, entry.overrideType));
            s_deckBuffsByPriority.Add(entry);
        }
        if (s_deckBuffsByPriority.isEmpty)
            m_card._ApplyAttributeModifier(wrapper, isAdd);
        else
        {
            var without = s_deckBuffsByPriority[0];
            s_deckBuffsByPriority.Add(wrapper);
            var withWrapper = s_deckBuffsByPriority[0];
            if (without.instanceUid != withWrapper.instanceUid)
            {
                m_card._ApplyAttributeModifier(isAdd ? without : withWrapper, false);
                m_card._ApplyAttributeModifier(isAdd ? withWrapper : without, true);
            }
        }
        s_deckBuffsByPriority.Clear();
    }
            [Rva(0x71c3b0)] public DeckBuffContainer() { throw new NoImpl(0x71c3b0); }
            static DeckBuffContainer() { } // .cctor 0x71c320: static data is imported from original memory
        }

        public partial class DeckBuffWrapper : IReusableObject, Torappu.ObjectPool.IReusable, IPtrObject, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>, IComparable<DeckBuffWrapper>
        {
            public DeckBuff data;
            public Blackboard blackboard;
            public int stackCnt;
            public string overrideBuffKey;
            public static uint s_globalCounter;
            public uint m_instanceUid;

            public BuffData buff
            {
                [Rva(0x71d6d0)] get { return data.buff; }
            }
            public bool showToastWhenAffect
            {
                [Rva(0x71d980)] get { throw new NoImpl(0x71d980); }
            }
            public string buffKey
            {
                [Rva(0x71d630)] get { if(!string.IsNullOrEmpty(overrideBuffKey))return overrideBuffKey;return data.buff==null?string.Empty:data.buff.buffKey; }
            }
            public BuffData.OverrideType overrideType
            {
                [Rva(0x71d910)] get { throw new NoImpl(0x71d910); }
            }
            public DeckBuffLifeType lifeType
            {
                [Rva(0x71d8b0)] get { return data.lifeType; }
            }
            public bool checkAffectInDeckAndDummy
            {
                [Rva(0x71d790)] get { return data.CheckAffectInDeckAndDummy(); }
            }
            public bool checkAffectInHand
            {
                [Rva(0x71d7f0)] get { throw new NoImpl(0x71d7f0); }
            }
            public bool checkAffectGetOffHand
            {
                [Rva(0x71d730)] get { throw new NoImpl(0x71d730); }
            }
            public uint instanceUid
            {
                [Rva(0x71d850)] get { return m_instanceUid; }
            }
            public long abnormalFlagMask
            {
                [Rva(0x71d3d0)] get { return 0; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0x71d430)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0x71d2b0)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0x71d370)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0x71d310)] get { return 0; }
            }
            public long attributeMask
            {
                [Rva(0x71d490)] get { if(data.buff==null || data.buff.attributes.attributeModifiers==null || data.buff.attributes.attributeModifiers.Length==0)return 0;long mask=0;foreach(var m in buff.attributes.attributeModifiers)mask|=1L<<(int)m.attributeType;return mask; }
            }
            [Rva(0x71ca40)] public static DeckBuffWrapper Create() { return new DeckBuffWrapper(); }
            [Rva(0x71cf50)] public void Init(DeckBuff buffData, Blackboard externalBlackboard) { data=buffData;blackboard=externalBlackboard==null?new Blackboard():Blackboard.Of(externalBlackboard);stackCnt=1;if(buffData.buff!=null)blackboard.Assign(buffData.buff.blackboard); }
            [Rva(0x71d0a0)] public void OnAllocate() { m_instanceUid=++s_globalCounter;Reset(); }
            [Rva(0x71d110)] public void OnRecycle() { Reset();m_instanceUid=0; }
            [Rva(0x71d180)] public void Reset() { data=default;blackboard?.Clear();stackCnt=1;overrideBuffKey=string.Empty; }
            [Rva(0x71cb00)] public bool GetValue(AttributeType attributeType, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0x71cb00); }
            [Rva(0x71c950)] public int CompareTo(DeckBuffWrapper other) { throw new NoImpl(0x71c950); }
            [Rva(0x71d250)] public DeckBuffWrapper() { }
        }

        public enum CardPolicy
        {
            DEFAULT = 0,
            UNIQUE = 1,
            QUEUED = 2,
        }

        public enum State
        {
            NONE = 0,
            READY = 1,
            USING = 2,
            RESPAWNING = 3,
            QUEUING = 4,
        }

        public enum ComboState
        {
            NONE = 0,
            READY = 1,
        }

        public enum DeckBuffLifeType
        {
            ALL_THE_TIME = 0,
            UNTIL_NEXT_SPAWN = 1,
        }

        public enum CardEffectType
        {
            NONE = 0,
            DURANCE = 1,
            UNDEPLOYABLE = 2,
            TAUNT = 3,
            DEVOURED = 4,
            MUTATION = 5,
            MHWRBG = 6,
            WTRMAN_DISTURB = 7,
            CHOSEN_ONE = 8,
            ASCENSION = 9,
            ANGEL2 = 10,
            RL5_RELIC_CARDG = 11,
            RL5_CANDLE = 12,
            KALTS2_S3 = 13,
            IGNITE = 14,
            E_NUM = 15,
        }

        public enum AdvancedCardBuildState
        {
            DEFAULT = 0,
            IN_SPECIAL_BUILD = 1,
        }

        public enum RechargeTiming
        {
            NORMAL = 0,
            ON_FINISH = 1,
        }


        public abstract partial class CardBuffModifier : IOverrideableDeckModifier
        {
            public CardBuff.ModifierType type { get; set; }
            public bool overrideValid { get; set; }
            public virtual string overrideKey
            {
                [Rva(0x7179d0)] get { throw new NoImpl(0x7179d0); }
            }
            public virtual FP overridePriority
            {
                [Rva(0x717a10)] get { throw new NoImpl(0x717a10); }
            }
            public virtual string cardBuffKey
            {
                [Rva(0x717990)] get { throw new NoImpl(0x717990); }
            }
            [Rva(0x552860)] public CardBuffModifier(CardBuff.ModifierType type) { this.type = type; }
            public T As<T>() where T : CardBuffModifier { throw new NoImpl(0x0); }
            [Rva(0x527f60)] public virtual void ApplyFirstPass(Card card, ref CardBuff.CardBuffOptions options) { }
            [Rva(0x527f60)] public virtual void ApplySecondPass(Card card, ref CardBuff.CardBuffOptions options) { }
            [Rva(0x527f60)] public virtual void ApplyModifierFinalPass(Card card, ref CardBuff.CardBuffOptions options) { }
            protected CardBuffModifier() { } // Placeholder: for subclasses and for loading snapshots
        }

        public partial class RuntimeCostModifier : CardBuffModifier
        {
            public int m_value;
            public FP m_rawCostScale;
            public FP m_multiplierMaxOffset;

            public int value
            {
                [Rva(0x52cd30)] get { return m_value; }
            }
            public FP scale
            {
                [Rva(0x523c40)] get { return m_rawCostScale; }
            }
            public FP multiplierMaxOffset
            {
                [Rva(0x5222c0)] get { return m_multiplierMaxOffset; }
            }
            [Rva(0x726f10)] public RuntimeCostModifier(int value, FP scale, FP multiplierMaxOffset) { m_value=value;m_rawCostScale=scale;type=CardBuff.ModifierType.RUNTIME_COST;m_multiplierMaxOffset=multiplierMaxOffset; }
            [Rva(0x726ce0)] public static RuntimeCostModifier CreateRuntimeModifier(int value, FP scale, FP multiplierMaxOffset) { throw new NoImpl(0x726ce0); }
            [Rva(0x726d70)] public static RuntimeCostModifier CreateRuntimeModifier(Blackboard blackboard) { if(!blackboard.ContainsKey("value") && !blackboard.ContainsKey("cost_scale") && !blackboard.ContainsKey("multiplier_max_offset"))return null;return new RuntimeCostModifier(blackboard.GetIntOrDefault("value",0,false),blackboard.GetFpOrDefault("cost_scale",(FP)1,false),blackboard.GetFpOrDefault("multiplier_max_offset",(FP)0,false)); }
            [Rva(0x527f60)] public virtual void Preprocess(Deck deck) { }
            [Rva(0x71e5c0)] public virtual bool TryGetCostDelta(Card card, out int costDelta) { costDelta=0;return false; }
            [Rva(0x726c40)] public override void ApplyFirstPass(Card card, ref CardBuff.CardBuffOptions options) { options.costDelta+=m_value;options.rawCostScale*=m_rawCostScale;options.respawnCostMaxMultiplierOffset+=m_multiplierMaxOffset; }
            protected RuntimeCostModifier() { } // Placeholder: for subclasses and for loading snapshots
        }

        public partial class RuntimeRespawnTimeModifier : CardBuffModifier
        {
            public FP m_value;
            public bool m_isOverride;
            public FP m_minValue;
            public FP m_maxValue;
            public bool m_isRatio;
            public bool m_disabled;
            public bool m_respawnStopped;
            public bool m_addRespawnCostMultCnt;

            public FP value
            {
                [Rva(0x523c50)] get { return m_value; }
            }
            public bool isRatio
            {
                [Rva(0x53ebb0)] get { return m_isRatio; }
            }
            public bool disabled
            {
                [Rva(0x53eb70)] get { return m_disabled; }
            }
            public bool respawnStopped
            {
                [Rva(0x727750)] get { return m_respawnStopped; }
            }
            public bool addRespawnCostMultCnt
            {
                [Rva(0x727740)] get { return m_addRespawnCostMultCnt; }
            }
            [Rva(0x727720)] public RuntimeRespawnTimeModifier() { type=CardBuff.ModifierType.RUNTIME_RESPAWN_TIME; }
            [Rva(0x727240)] public static RuntimeRespawnTimeModifier CreateRuntimeModifier(FP value, bool isRatio, bool disabled, bool addRespawnCostMultCnt, bool respawnStopped, FP minValue, FP maxValue, bool isOverride) { return new RuntimeRespawnTimeModifier{type=CardBuff.ModifierType.RUNTIME_RESPAWN_TIME,m_value=value,m_isRatio=isRatio,m_disabled=disabled,m_addRespawnCostMultCnt=addRespawnCostMultCnt,m_respawnStopped=respawnStopped,m_minValue=minValue,m_maxValue=maxValue,m_isOverride=isOverride}; }
            [Rva(0x7271b0)] public static RuntimeRespawnTimeModifier CreateRuntimeModifierRespawnCostMultCnt() { throw new NoImpl(0x7271b0); }
            [Rva(0x727300)] public static RuntimeRespawnTimeModifier CreateRuntimeModifier(FP value, bool isRatio, bool disabled, bool addRespawnCostMultCnt, bool respawnStopped, bool isOverride) { throw new NoImpl(0x727300); }
            [Rva(0x7273f0)] public static RuntimeRespawnTimeModifier CreateRuntimeModifier(Blackboard blackboard, bool isRatio) { FP min=blackboard.GetFpOrDefault("min_respawn_time",(FP)0,false),max=blackboard.GetFpOrDefault("max_respawn_time",(FP)(-1),false);if(blackboard.ContainsKey("respawn_disabled"))return CreateRuntimeModifier(FP.Zero,false,true,true,false,min,max,false);if(blackboard.ContainsKey("respawn_stopped"))return CreateRuntimeModifier(FP.Zero,false,false,true,true,min,max,false);if(blackboard.ContainsKey("respawn_time")){bool over=blackboard.GetBoolOrDefault("is_override_respawn_time",false,false);return CreateRuntimeModifier(blackboard.GetFP("respawn_time"),isRatio,false,!blackboard.ContainsKey("not_add_respawn_cost_cnt"),false,min,max,over);}if(blackboard.ContainsKey("not_add_respawn_cost_cnt"))return CreateRuntimeModifier(FP.Zero,false,false,!blackboard.GetBoolOrDefault("not_add_respawn_cost_cnt",true,true),false,min,max,false);return null; }
            [Rva(0x726f60)] public override void ApplyFirstPass(Card card, ref CardBuff.CardBuffOptions options) { if(m_disabled)options.respawnDisabled=true;else if(!m_isRatio){if(m_isOverride)options.respawnTime=m_value;else options.respawnTime+=m_value;}if(m_respawnStopped)options.respawnTimerStopped=true;options.addRespawnCostMultCnt&=m_addRespawnCostMultCnt; }
            [Rva(0x727130)] public override void ApplySecondPass(Card card, ref CardBuff.CardBuffOptions options) { if(m_isRatio)options.respawnTime*=SharedUtils.ProcessFinalScaler(m_value); }
            [Rva(0x727010)] public override void ApplyModifierFinalPass(Card card, ref CardBuff.CardBuffOptions options) { if(m_maxValue>=FP.Zero)options.respawnTime=(FP)MathUtil.Clamp((float)options.respawnTime,(float)m_minValue,(float)m_maxValue); }
        }

        public partial class RemainingRespawnTimeModifier : CardBuffModifier
        {
            public FP m_respawnTimeMaxMult;
            public FP m_value;
            public bool m_isRatio;

            public FP respawnTimeMaxMult
            {
                [Rva(0x523c50)] get { return m_respawnTimeMaxMult; }
            }
            public FP value
            {
                [Rva(0x523c40)] get { return m_value; }
            }
            public bool isRatio
            {
                [Rva(0x726c30)] get { return m_isRatio; }
            }
            [Rva(0x726c10)] public RemainingRespawnTimeModifier() { throw new NoImpl(0x726c10); }
            [Rva(0x726b90)] public static RemainingRespawnTimeModifier CreateRuntimeModifier(FP value, bool isRatio) { throw new NoImpl(0x726b90); }
            [Rva(0x726930)] public static RemainingRespawnTimeModifier CreateRuntimeModifierByMaxMult(FP value) { throw new NoImpl(0x726930); }
            [Rva(0x7269e0)] public static RemainingRespawnTimeModifier CreateRuntimeModifier(Blackboard blackboard, bool isRatio) { if(blackboard.ContainsKey("remaining_respawn_time"))return CreateRuntimeModifier(blackboard.GetFP("remaining_respawn_time"),isRatio);if(!blackboard.ContainsKey("respawn_time_max_mult"))return null;return new RemainingRespawnTimeModifier{type=CardBuff.ModifierType.REMAINING_RESPAWN_TIME,m_respawnTimeMaxMult=blackboard.GetFP("respawn_time_max_mult"),m_value=FP.Zero,m_isRatio=false}; }
            [Rva(0x726700)] public override void ApplyFirstPass(Card card, ref CardBuff.CardBuffOptions options) { throw new NoImpl(0x726700); }
            [Rva(0x726850)] public override void ApplySecondPass(Card card, ref CardBuff.CardBuffOptions options) { throw new NoImpl(0x726850); }
        }

        public partial class MiscSettingModifier : CardBuffModifier
        {
            public bool m_dontOccupyDeployCnt;
            public bool m_dontOccupyMaxDeployCnt;
            public bool m_notValidToBuild;
            public AdditionalBuildCondition m_additionalBuildCondition;
            public bool m_ignoreRespawningState;
            public AdvancedCardBuildState advancedCardBuildState;

            public bool dontOccupyDeployCnt
            {
                [Rva(0x536ac0)] get { return m_dontOccupyDeployCnt; }
            }
            public bool dontOccupyMaxDeployCnt
            {
                [Rva(0x71fde0)] get { return m_dontOccupyMaxDeployCnt; }
            }
            public bool ignoreRespawningState
            {
                [Rva(0x71fdf0)] get { return m_ignoreRespawningState; }
            }
            public AdditionalBuildCondition additionalBuildCondition
            {
                [Rva(0x71fdc0)] get { throw new NoImpl(0x71fdc0); }
            }
            [Rva(0x71fd30)] public MiscSettingModifier() { throw new NoImpl(0x71fd30); }
            [Rva(0x71fd50)] public MiscSettingModifier(bool dontOccupyDeployCnt, AdditionalBuildCondition additionalBuildCondition, bool ignoreRespawningState, bool dontOccupyMaxDeployCnt, bool notValidToBuild) { m_additionalBuildCondition=additionalBuildCondition;m_dontOccupyMaxDeployCnt=dontOccupyMaxDeployCnt;m_dontOccupyDeployCnt=dontOccupyDeployCnt;m_ignoreRespawningState=ignoreRespawningState;m_notValidToBuild=notValidToBuild;type=CardBuff.ModifierType.MISC; }
            [Rva(0x71f9a0)] public static MiscSettingModifier CreateRuntimeModifier(Blackboard blackboard) { var c=new AdditionalBuildCondition{additionalBuildableType=(BuildableType)blackboard.GetIntOrDefault("buildable_type",0,false),additionalAdvancedBuildableMask=(AdvancedBuildableMask)blackboard.GetIntOrDefault("advanced_buildable_mask",0,false),excludeNoTargetTile=blackboard.GetBoolOrDefault("exclude_no_target_tile",false,false),excludeOccupiedByWalkEnemy=blackboard.GetBoolOrDefault("exclude_occupied_by_walk_enemy",false,false),allowWalkEnemyInHostRange=blackboard.GetBoolOrDefault("allow_walk_enemy_in_host_range",false,false),checkManuallyBuildableType=blackboard.GetBoolOrDefault("check_manually_buildable_type",false,false),manuallyBuildableType=(BuildableType)blackboard.GetIntOrDefault("manually_buildable_type",0,false),dynamicBuildConditionMask=blackboard.GetIntOrDefault("dynamic_build_condition_mask",0,false),ignoreBuildableTypeTileTypes=(TileTypesMask)blackboard.GetIntOrDefault("ignore_buildable_type_tile_types",0,false)};bool first=blackboard.GetBoolOrDefault("dont_occupy_deploy_cnt",false,false),max=blackboard.GetBoolOrDefault("dont_occupy_max_deploy_cnt",false,false),ignore=blackboard.GetBoolOrDefault("ignore_respawning_state",false,false),invalid=blackboard.GetBoolOrDefault("not_valid_to_build",false,false);return new MiscSettingModifier(first,c,ignore,max,invalid); }
            [Rva(0x71fd20)] public virtual bool IsTriggered(Card card, out CardBuff.LifeType lifeType) { throw new NoImpl(0x71fd20); }
            [Rva(0x527f60)] public virtual void Preprocess(Deck deck) { }
            [Rva(0x71f8b0)] public override void ApplyFirstPass(Card card, ref CardBuff.CardBuffOptions options) { options.dontOccupyDeployCnt|=m_dontOccupyDeployCnt;options.additionalBuildCondition.additionalBuildableType|=m_additionalBuildCondition.additionalBuildableType;options.additionalBuildCondition.additionalAdvancedBuildableMask|=m_additionalBuildCondition.additionalAdvancedBuildableMask;options.additionalBuildCondition.excludeNoTargetTile|=m_additionalBuildCondition.excludeNoTargetTile;options.additionalBuildCondition.excludeOccupiedByWalkEnemy|=m_additionalBuildCondition.excludeOccupiedByWalkEnemy;options.additionalBuildCondition.allowWalkEnemyInHostRange|=m_additionalBuildCondition.allowWalkEnemyInHostRange;options.additionalBuildCondition.checkManuallyBuildableType|=m_additionalBuildCondition.checkManuallyBuildableType;options.additionalBuildCondition.manuallyBuildableType|=m_additionalBuildCondition.manuallyBuildableType;options.additionalBuildCondition.dynamicBuildConditionMask|=m_additionalBuildCondition.dynamicBuildConditionMask;options.additionalBuildCondition.ignoreBuildableTypeTileTypes|=m_additionalBuildCondition.ignoreBuildableTypeTileTypes;options.ignoreRespawningState|=m_ignoreRespawningState;options.dontOccupyMaxDeployCnt|=m_dontOccupyMaxDeployCnt;options.notValidToBuildByCardBuff|=m_notValidToBuild;options.advancedCardBuildState|=advancedCardBuildState; }
        }

        public partial class CardBuff
        {
            public LifeType m_lifeType;
            public ObjectPtr<Buff> m_owner;
            public uint m_sourceCardUid;
            public CardBuffModifier[] m_modifiers;
            public string m_key;
            public string m_stackKey;
            public FP m_remainingTime;
            public Func<object, bool> m_extraCardBuildableChecker;

            public string cardAnimOnPlay { get; set; }
            public LifeType lifeType
            {
                [Rva(0x7189c0)] get { return m_lifeType; }
            }
            public string key
            {
                [Rva(0x718960)] get { return m_key; }
            }
            public string stackKey
            {
                [Rva(0x718b30)] get { return m_stackKey; }
            }
            public uint sourceCardUid
            {
                [Rva(0x718ad0)] get { return m_sourceCardUid; }
            }
            public Buff owner
            {
                [Rva(0x718a20)] get { if((m_lifeType==LifeType.HOLD_BY_BUFF || m_lifeType==LifeType.UNTIL_NEXT_SPAWN_SYNC_WITH_BUFF) && m_owner.isValid)return m_owner.Lock();return null; }
            }
            [Rva(0x718140)] public CardBuff(string key, LifeType lifeType, string cardAnimOnPlay, CardBuffModifier[] modifiers) { m_modifiers=new CardBuffModifier[6];m_remainingTime=(FP)(-1);m_owner=(Buff)null;m_lifeType=lifeType;this.cardAnimOnPlay=cardAnimOnPlay;for(int i=0;i<(modifiers?.Length??0);i++)if(modifiers[i]!=null)m_modifiers[(int)modifiers[i].type]=modifiers[i];m_key=key;m_stackKey=key; }
            [Rva(0x7183a0)] public CardBuff(Card sourceCard, LifeType lifeType, string key, string cardAnimOnPlay, CardBuffModifier[] modifiers) { throw new NoImpl(0x7183a0); }
            [Rva(0x718640)] public CardBuff(Buff sourceBuff, LifeType lifeType, string key, string cardAnimOnPlay, CardBuffModifier[] modifiers) { m_modifiers=new CardBuffModifier[6];m_remainingTime=(FP)(-1);m_owner=new ObjectPtr<Buff>(sourceBuff);m_lifeType=lifeType;this.cardAnimOnPlay=cardAnimOnPlay;for(int i=0;i<(modifiers?.Length??0);i++)if(modifiers[i]!=null)m_modifiers[(int)modifiers[i].type]=modifiers[i];if(m_owner.isValid){m_key=string.IsNullOrEmpty(key)?m_owner.obj.key:key;m_stackKey=m_owner.obj.overrideKey;} }
            [Rva(0x717b60)] public void ApplyModifiersFirstPass(Card card, ref CardBuffOptions options) { for(int i=0;i<(m_modifiers?.Length??0);i++)m_modifiers[i]?.ApplyFirstPass(card,ref options); }
            [Rva(0x717c60)] public void ApplyModifiersSecondPass(Card card, ref CardBuffOptions options) { for(int i=0;i<(m_modifiers?.Length??0);i++)m_modifiers[i]?.ApplySecondPass(card,ref options); }
            [Rva(0x717a60)] public void ApplyModifierFinalPass(Card card, ref CardBuffOptions options) { for(int i=0;i<(m_modifiers?.Length??0);i++)m_modifiers[i]?.ApplyModifierFinalPass(card,ref options); }
            [Rva(0x7180d0)] public void SetRemainingTime(FP remainingTime) { m_remainingTime = remainingTime; }
            [Rva(0x718050)] public void SetExtraCardBuildableChecker(Func<object, bool> checker) { m_extraCardBuildableChecker = checker; }
            [Rva(0x717e00)] public bool HasExtraBuildableChecker(int mask) { return m_extraCardBuildableChecker!=null && m_modifiers[4] is MiscSettingModifier m && (m.additionalBuildCondition.dynamicBuildConditionMask & mask)>0; }
            [Rva(0x717d60)] public bool CheckExtraBuildableFromCardBuff(object param) { return m_extraCardBuildableChecker==null || m_extraCardBuildableChecker(param); }
            [Rva(0x717f30)] public bool OnTick(FP deltaTime) { throw new NoImpl(0x717f30); }
            protected CardBuff() { } // Placeholder: for subclasses and for loading snapshots

            public enum LifeType
            {
                UNTIL_NEXT_SPAWN = 0,
                HOLD_BY_BUFF = 1,
                ALL_THE_TIME = 2,
                UNTIL_NEXT_SPAWN_SYNC_WITH_BUFF = 3,
                IMMEDIATELY = 4,
                UNTIL_NEXT_SPAWN_DECK_TRIGGER_ONCE = 5,
                LIMITED = 6,
            }

            public enum ModifierType
            {
                NONE = 0,
                RUNTIME_COST = 1,
                RUNTIME_RESPAWN_TIME = 2,
                REMAINING_RESPAWN_TIME = 3,
                MISC = 4,
                APPEARANCE = 5,
                E_NUM = 6,
            }

            public partial struct CardBuffOptions
            {
                public FP respawnTime;
                public bool respawnDisabled;
                public FP respawnTimeMaxMult;
                public int costDelta;
                public FP rawCostScale;
                public FP respawnCostMaxMultiplierOffset;
                public bool addRespawnCostMultCnt;
                public bool dontOccupyDeployCnt;
                public bool notValidToBuildByCardBuff;
                public bool dontOccupyMaxDeployCnt;
                public AdditionalBuildCondition additionalBuildCondition;
                public FP remainingRespawnTime;
                public BattleCharacterData appearanceData;
                public bool ignoreRespawningState;
                public bool respawnTimerStopped;
                public AdvancedCardBuildState advancedCardBuildState;

            }
        }
    }

    public partial class CharacterCard : Card
    {
        public override bool isInfinity
        {
            [Rva(0x719230)] get { return true; }
        }
        public override bool isFull
        {
            [Rva(0x7191d0)] get { return true; }
        }
        public override int initialCnt
        {
            [Rva(0x719170)] get { return 1; }
        }
        public override CardPolicy cardPolicy
        {
            [Rva(0x719110)] get { return CardPolicy.UNIQUE; }
        }
        [Rva(0x718fa0)] public override bool TouchPrefab(Action<Character> cb) { throw new NoImpl(0x718fa0); }
        [Rva(0x718e90)] public override Character SpawnInternal(SharedConsts.Direction direction, Tile tile, bool spawnManually, bool freelyFromDeck, SpawnDetailsTracker spawnDetailsTracker) { return BattleController.instance.CreateCharacter(this,direction,tile,spawnManually,freelyFromDeck,spawnDetailsTracker,false); }
        [Rva(0x718d80)] public override Character CreateDummy(AdditionalBuildCondition additionalBuildCondition, bool useOutline) { throw new NoImpl(0x718d80); }
        [Rva(0x718c10)] public override bool CheckBuildable(Tile tile, bool checkHost, bool spawnManually, bool ignoreAdvancedBuildableMask) { if(!BattleController.instance.isLegionMode && occupiedRemainingCharacterCnt && BattleController.instance.GetRemainingAvailableCharacterCnt(playerSide)<1)return false;return base.CheckBuildable(tile,checkHost,spawnManually,ignoreAdvancedBuildableMask); }
        [Rva(0x719080)] public CharacterCard(BattleCharacterData data, Deck deck) { throw new NoImpl(0x719080); }
        protected CharacterCard() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class TokenCard : Card
    {
        public CardPolicy m_cardPolicy;
        public bool m_hostIsAlive;
        public int m_spawnedCnt;
        public bool m_rechargeOnlyOnce;
        public int m_rechargeCnt;
        public bool m_isInfinity;
        public bool m_ignoreExcludeFromBattle;
        public bool m_notShowInDeck;
        public bool m_asRewardCardInLegionMode;
        public bool m_isRallyPoint;

        public override CardPolicy cardPolicy
        {
            [Rva(0x72c760)] get { return m_cardPolicy; }
        }
        public override bool isInfinity
        {
            [Rva(0x72caf0)] get { return m_isInfinity; }
        }
        public override bool ignoreExcludeFromBattle
        {
            [Rva(0x72c890)] get { return m_ignoreExcludeFromBattle; }
        }
        public override bool notShowInDeck
        {
            [Rva(0x72cd70)] get { return base.notShowInDeck||m_notShowInDeck; }
        }
        public override bool asRewardCardInLegionMode
        {
            [Rva(0x72c700)] get { return m_asRewardCardInLegionMode; }
        }
        public override bool isFull
        {
            [Rva(0x72c960)] get { throw new NoImpl(0x72c960); }
        }
        public override bool isHiddenByCardState
        {
            [Rva(0x72ca70)] get { return base.isHiddenByCardState||!m_hostIsAlive; }
        }
        public override bool readyToSpawn
        {
            [Rva(0x72cf00)] get { return (isInfinity || !isMaxDeployed) && base.readyToSpawn; }
        }
        public override bool readyToSpawnWithoutCheckCost
        {
            [Rva(0x72ce40)] get { throw new NoImpl(0x72ce40); }
        }
        public override int cost
        {
            [Rva(0x72c7c0)] get { throw new NoImpl(0x72c7c0); }
        }
        public override int rawCost
        {
            [Rva(0x72cde0)] get { throw new NoImpl(0x72cde0); }
        }
        public override bool isMaxDeployed
        {
            [Rva(0x72cb50)] get { throw new NoImpl(0x72cb50); }
        }
        public bool hostIsAlive
        {
            [Rva(0x72c830)] get { return m_hostIsAlive; }
        }
        public override int initialCnt
        {
            [Rva(0x72c8f0)] get { throw new NoImpl(0x72c8f0); }
        }
        [Rva(0x72c650)] public TokenCard(BattleCharacterData data, Deck deck) { throw new NoImpl(0x72c650); }
        [Rva(0x72b320)] public override void Init(IList<DeckModifier> deckModifiers) { throw new NoImpl(0x72b320); }
        [Rva(0x72c480)] public override bool TouchPrefab(Action<Character> cb) { throw new NoImpl(0x72c480); }
        [Rva(0x72c390)] public override Character SpawnInternal(SharedConsts.Direction direction, Tile tile, bool spawnManually, bool freelyFromDeck, SpawnDetailsTracker spawnDetailsTracker) { return BattleController.instance.CreateToken(this, direction, tile, spawnManually, freelyFromDeck, spawnDetailsTracker); }
        [Rva(0x72ad00)] public override Character CreateDummy(AdditionalBuildCondition additionalBuildCondition, bool useOutline) { throw new NoImpl(0x72ad00); }
        [Rva(0x72be40)] public override void Recharge(int cnt, RechargeTiming timing, bool refreshRemainingCnt) { throw new NoImpl(0x72be40); }
        [Rva(0x72ae80)] public void ForceRecharge(int cnt, RechargeTiming timing, bool refreshRemainingCnt, bool extendMaxDeployCnt) { throw new NoImpl(0x72ae80); }
        [Rva(0x72c0c0)] public void RefreshTokenDeployAndDeckStackCnt(int maxDeployCntAddition, int maxDeployStackCntAddition) { throw new NoImpl(0x72c0c0); }
        [Rva(0x72bc10)] public void OnHostSpawned() { m_hostIsAlive=true; }
        [Rva(0x72bbb0)] public void OnHostRecycled() { m_hostIsAlive = false; }
        [Rva(0x72bd80)] public override void OnSpawned(Character inst, SharedConsts.Direction direction, GridPosition gridPos, bool spawnManually) { base.OnSpawned(inst, direction, gridPos, spawnManually); if (!dontOccupyMaxDeployCnt) m_spawnedCnt++; }
        [Rva(0x72bc70)] public override void OnRecycle() { base.OnRecycle(); if (!dontOccupyMaxDeployCnt) m_spawnedCnt--; }
        [Rva(0x72b970)] public override void OnFetchDataFromPrefab(Character character) { throw new NoImpl(0x72b970); }
        [Rva(0x72bcf0)] public override void OnReset() { throw new NoImpl(0x72bcf0); }
        protected TokenCard() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class DeckRawCostOverrideManager
    {
        public Deck m_deck;
        public DeckRawCostOverrideData data;
        public string m_deckRawCostOverriderKey;
        public uint m_attachedFrame;

        public string deckRawCostOverriderKey
        {
            [Rva(0x71ee30)] get { return m_deckRawCostOverriderKey; }
        }
        public uint attachedFrame
        {
            [Rva(0x71edd0)] get { return m_attachedFrame; }
        }
        [Rva(0x71e950)] public void Init(Deck deck) { throw new NoImpl(0x71e950); }
        [Rva(0x71eb50)] public bool TryGetOverrideRawCostData(uint cardUid, out int overrideCostData) { overrideCostData=0;if(data==null || m_deck.FindCard(cardUid)==null || !data.overrideCardUidSourceCost.TryGetValue(cardUid,out var cost))return false;overrideCostData=data.minCost<1 ? cost : MathUtil.Max(data.minCost,cost);return true; }
        [Rva(0x71ea80)] public void Reset() { throw new NoImpl(0x71ea80); }
        [Rva(0x71e870)] public void Apply(string deckRawCostOverriderKey, DeckRawCostOverrideData deckRawCostOverrider) { { if (deckRawCostOverrider == null) return; data = deckRawCostOverrider; m_deckRawCostOverriderKey = deckRawCostOverriderKey; m_attachedFrame = (uint)BattleController.fixedFrameCnt; } }
        [Rva(0x71e9d0)] public bool RemoveRawCostOverriderDataByCardUid(uint cardUid) { { return data != null && data.overrideCardUidSourceCost != null && data.overrideCardUidSourceCost.Remove(cardUid); } }
        [Rva(0x71ecc0)] public DeckRawCostOverrideManager() { throw new NoImpl(0x71ecc0); }
    }

    public partial class DeckRawCostOverrideData
    {
        public ListDict<uint, int> overrideCardUidSourceCost;
        public int minCost;

        [Rva(0x71e790)] public void Reset() { throw new NoImpl(0x71e790); }
        [Rva(0x71e7e0)] public DeckRawCostOverrideData() { throw new NoImpl(0x71e7e0); }
    }

    public partial struct Options
    {
        public string[] excludeCharIdList;

    }

    public partial class DeckManagedCardBuffController
    {
        public List<ManagedCardBuff> m_allTimeCardBuffs;
        public List<ManagedComboDrawCardBuff> m_comboDrawCardBuffs;

        [Rva(0x71e110)] public void RegisterCardBuff(Card card, Card.CardBuff cardBuff) { throw new NoImpl(0x71e110); }
        [Rva(0x71e260)] public void RegisterComboDrawCardBuff(Card card, Card.CardBuff cardBuff, DeckSelector selector, bool excludeTokenAndTrap) { throw new NoImpl(0x71e260); }
        [Rva(0x71dfc0)] public void OnCardDrawn(Card card) { foreach(var buff in m_comboDrawCardBuffs)buff.OnCardDrawn(card); }
        [Rva(0x71de20)] public void Init() { throw new NoImpl(0x71de20); }
        [Rva(0x71e450)] public DeckManagedCardBuffController() { throw new NoImpl(0x71e450); }

        public partial class ManagedCardBuff
        {
            public Card owner;
            public Card.CardBuff cardBuff;

            [Rva(0x71f440)] public void AddCardBuffToOwner() { throw new NoImpl(0x71f440); }
            [Rva(0x71f4b0)] public void RemoveCardBuffFromOwner() { throw new NoImpl(0x71f4b0); }
            [Rva(0x71f520)] public ManagedCardBuff() { }
        }

        public partial class ManagedComboDrawCardBuff : ManagedCardBuff
        {
            public DeckSelector selector;
            public bool excludeTokenAndTrap;
            public bool m_isActive;

            [Rva(0x71f580)] public void OnCardDrawn(Card card) { throw new NoImpl(0x71f580); }
            [Rva(0x71f750)] public ManagedComboDrawCardBuff() { throw new NoImpl(0x71f750); }
        }
    }

    public partial class SpawnDetailsTracker
    {
        public bool isSpawnOperationSucceed;
        public OverlapLikeOperationDetail overlapLikeOperationDetail;

        [Rva(0x72a1b0)] public void Reset() { isSpawnOperationSucceed=false;overlapLikeOperationDetail=default; }
        [Rva(0x72a210)] public SpawnDetailsTracker() { }

        public partial struct OverlapLikeOperationDetail
        {
            public bool isOverlapLikeOperation;
            public bool ignoreRespawn;
            public bool needSetCardStateAfterOverlapLikeOperation;
            public Card.State newState;

        }
    }
}
