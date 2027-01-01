using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Tile : VisualObject, IPtrObject, IComparable<Tile>
{
    public static uint s_tileInstCounter;
    public string _tileKey;
    public float _height;
    public float _locateHeightOffset;
    public bool _forceBoxCollider;
    public TileGraphic _graphic;
    public List<TileGraphic> _allGraphicList;
    public string _effect;
    public bool _setHoldEffectToEffectHolder;
    public TileData _data;
    public MapLayer _mapLayer;
    public bool _injectEnvDmgFlagToBlackboard;
    public int m_triggerCnt;
    public Blackboard m_blackboard;
    public TileData m_data;
    public Options m_originOptions;
    public Options m_cachedOptions;
    public float m_baseHeight;
    public float m_tokenOverlapHeight;
    public GameObject m_effectHolder;
    public TileDynamicPositionController m_dynamicPositionController;
    public Dictionary<Transform, DefaultTransformStatus> m_defaultTransformStatus;
    public TileAppendInfo m_tileAppendInfo;
    public TileInfoMask m_tileInfo;
    public Dictionary<ObjectPtr<Character>, List<TileGraphic>> m_extraTileGraphic;
    public bool m_enableOverlap;
    public bool m_onlyManuallyOverlap;
    public bool m_blockManuallySpawn;
    public float m_additionalFriction;
    public MotionMode m_lastCharMotionMode;
    public TileTypesMask m_tileTypes;
    public List<TileEffectSpec> m_tileEffectSpecs;
    public SortedDoubleBufferedBuildSlots m_buildSlots;
    public DoubleBufferedList<ObjectPtr<Enemy>> m_enemies;
    public List<ITileListener> m_listeners;
    public List<ITileBuildableChecker> m_extraBuildableCheckers;
    public int[] m_gotoDirectionalPassableMask;
    public Behaviour[] m_behaviours;
    public Dictionary<string, SharedTileEffectState> m_sharedEffects;
    public bool m_sharedEffectsDisabled;

    public ObjectPtr<Character> buildSlot
    {
        [Rva(0x91fbe0)] get { while(m_buildSlots.count>0){var first=System.Linq.Enumerable.First(m_buildSlots);if(first.isValid)return first;m_buildSlots.Remove(first);}return (Character)null; }
    }
    public int tileBuildSlotsCount
    {
        [Rva(0x9212b0)] get { while(m_buildSlots.count>=1){var first=System.Linq.Enumerable.First(m_buildSlots);if(first.isValid)return m_buildSlots.count;m_buildSlots.Remove(first);}return 0; }
    }
    public MotionMode charBlockMotionMode
    {
        [Rva(0x91fec0)] get { return m_dynamicPositionController == null ? MotionMode.WALK : m_dynamicPositionController.charMotionMode; }
    }
    public TileDynamicPositionController dynamicPositionController
    {
        [Rva(0x91ff90)] get { if(m_dynamicPositionController==null){m_dynamicPositionController=new TileDynamicPositionController();m_dynamicPositionController.Init(this);}return m_dynamicPositionController; }
    }
    public IEnumerator<ObjectPtr<Character>> slotEnumerator
    {
        [Rva(0x921230)] get { return m_buildSlots.GetEnumerator(); }
    }
    public List<ITileBuildableChecker> extraBuildableCheckers
    {
        [Rva(0x920220)] get { return m_extraBuildableCheckers; }
    }
    public uint instanceUid { get; set; }
    public float height
    {
        [Rva(0x9204b0)] get { float z = m_dynamicPositionController == null ? 0f : m_dynamicPositionController.dynamicPositionDelta.z; return z + m_baseHeight + m_tokenOverlapHeight; }
    }
    public bool enableOverlap
    {
        [Rva(0x9201c0)] get { return m_enableOverlap; }
        [Rva(0x921740)] set { m_enableOverlap = value; }
    }
    public bool onlyManuallyOverlap
    {
        [Rva(0x920ec0)] get { return m_onlyManuallyOverlap; }
        [Rva(0x921b90)] set { m_onlyManuallyOverlap = value; }
    }
    public bool blockManuallySpawn
    {
        [Rva(0x91fb80)] get { return m_blockManuallySpawn; }
        [Rva(0x9216d0)] set { m_blockManuallySpawn = value; }
    }
    public float locateHeight
    {
        [Rva(0x920c90)] get { float d=m_dynamicPositionController==null?0f:m_dynamicPositionController.dynamicPositionDelta.z;return d + m_baseHeight + _locateHeightOffset + m_tokenOverlapHeight; }
    }
    public float locateHeightOffset
    {
        [Rva(0x920c30)] get { return _locateHeightOffset; }
    }
    public float additionalFriction
    {
        [Rva(0x91f9a0)] get { return m_additionalFriction; }
    }
    public bool isEndPosTile
    {
        [Rva(0x920660)] get { return tileKey.IndexOf("tile_end",StringComparison.Ordinal)>=0; }
    }
    public bool isStartPosTile
    {
        [Rva(0x920ae0)] get { return tileKey.Contains("tile_start"); }
    }
    public bool isTelTile
    {
        [Rva(0x920b70)] get { throw new NoImpl(0x920b70); }
    }
    public string tileKey
    {
        [Rva(0x921520)] get { return string.IsNullOrEmpty(_tileKey)?name:_tileKey; }
    }
    public string tileName
    {
        [Rva(0x9215a0)] get { throw new NoImpl(0x9215a0); }
    }
    public string tileDescription
    {
        [Rva(0x921400)] get { throw new NoImpl(0x921400); }
    }
    public bool buildSlotsOverlapped
    {
        [Rva(0x91fdf0)] get { throw new NoImpl(0x91fdf0); }
    }
    public bool buildSlotsOverlappedTwice
    {
        [Rva(0x91fd80)] get { throw new NoImpl(0x91fd80); }
    }
    public TileTypesMask TileTypesMask
    {
        [Rva(0x91f8e0)] get { if(m_tileTypes==TileTypesMask.NONE)m_tileTypes=BattleMiscDB.instance.GetTileTypesMask(tileKey);return m_tileTypes; }
    }
    public bool isFunctional
    {
        [Rva(0x9206f0)] get { throw new NoImpl(0x9206f0); }
    }
    public Bounds mapBoundsFromHeight
    {
        [Rva(0x920d30)] get { throw new NoImpl(0x920d30); }
    }
    public TileGraphic graphic
    {
        [Rva(0x920360)] get { return _graphic; }
    }
    public List<TileGraphic> allGraphicList
    {
        [Rva(0x91fa60)] get { return _allGraphicList; }
    }
    public BuildableType buildableType
    {
        [Rva(0x91fe60)] get { return m_cachedOptions.buildableType; }
    }
    public MotionMask passableMask
    {
        [Rva(0x921010)] get { return m_cachedOptions.passableMask; }
    }
    public TileData.HeightType heightType
    {
        [Rva(0x920450)] get { return m_cachedOptions.heightType; }
    }
    public TileData.HeightType originHeightType
    {
        [Rva(0x920fb0)] get { throw new NoImpl(0x920fb0); }
    }
    public PlayerSideMask playerSideMask
    {
        [Rva(0x9210d0)] get { return _data.playerSideMask; }
    }
    public MapLayer mapLayer
    {
        [Rva(0x920e60)] get { return _mapLayer; }
    }
    public PlayerSide playerSide
    {
        [Rva(0x921180)] get { throw new NoImpl(0x921180); }
    }
    public AdvancedBuildableMask advancedBuildableMask
    {
        [Rva(0x91fa00)] get { return m_cachedOptions.advancedBuildMask; }
    }
    public Options options
    {
        [Rva(0x920f20)] get { return m_cachedOptions; }
    }
    public bool isHighland
    {
        [Rva(0x9208e0)] get { return _data.heightType==TileData.HeightType.HIGHLAND; }
    }
    public bool isLowland
    {
        [Rva(0x920990)] get { return _data.heightType==TileData.HeightType.LOWLAND; }
    }
    public bool isHidden
    {
        [Rva(0x920830)] get { return m_cachedOptions.advancedBuildMask == AdvancedBuildableMask.HIDE; }
    }
    public bool isMeleeBlockable
    {
        [Rva(0x920a40)] get { return m_blackboard!=null && m_blackboard.TryGetBool("tile_blockable",out bool b) ? b : !isHighland; }
    }
    public TileGraphic.HighlightType highlightType
    {
        [Rva(0x920540)] get { throw new NoImpl(0x920540); }
        [Rva(0x9217b0)] set { throw new NoImpl(0x9217b0); }
    }
    public Dictionary<ObjectPtr<Character>, List<TileGraphic>> extraTileGraphic
    {
        [Rva(0x920280)] get { m_extraTileGraphic ??= new Dictionary<ObjectPtr<Character>,List<TileGraphic>>();RefreshExtraTileGraphic(false);return m_extraTileGraphic; }
    }
    public TileInfoMask tileInfo
    {
        [Rva(0x9214c0)] get { return m_tileInfo; }
    }
    public virtual int moveCost
    {
        [Rva(0x909e60)] get { return m_cachedOptions.overrideObstacleLikeMoveCost ? 1000 : 1; }
    }
    public virtual TilePathCostCategory pathCostCategory
    {
        [Rva(0x921070)] get { return (TilePathCostCategory)0; }
    }
    public virtual bool isObstacleLike
    {
        [Rva(0x909dd0)] get { return moveCost > 999; }
    }
    public virtual bool isHoleLike
    {
        [Rva(0x907b20)] get { return false; }
    }
    public virtual bool triggerable
    {
        [Rva(0x921610)] get { return maxTriggerCnt<0||m_triggerCnt<maxTriggerCnt; }
    }
    public virtual int maxTriggerCnt
    {
        [Rva(0x902de0)] get { return 0; }
    }
    public TileData data
    {
        [Rva(0x91ff30)] get { return _data; }
    }
    public Blackboard blackboard
    {
        [Rva(0x91fac0)] get { return m_blackboard ??= new Blackboard(); }
    }
    public bool hasEffectHolder
    {
        [Rva(0x9203c0)] get { throw new NoImpl(0x9203c0); }
    }
    public virtual Transform effectHolder
    {
        [Rva(0x920060)] get { if(m_effectHolder==null){m_effectHolder=new GameObject("EffectHolder");m_effectHolder.transform.parentInternal=transform;Misc.Reset(m_effectHolder.transform);}return m_effectHolder.transform; }
    }
    [Rva(0x918450)] public virtual int GetMoveCost(PathCostProfile profile) { if(profile!=0 && (int)pathCostCategory==1 && ((int)profile&1)!=0)return 1;return moveCost; }
    [Rva(0x919470)] public virtual bool IsObstacleLike(PathCostProfile profile) { throw new NoImpl(0x919470); }
    [Rva(0x916e50)] public int CompareTo(Tile another) { throw new NoImpl(0x916e50); }
    [Rva(0x918ce0)] public virtual void Init(TileData tileData, GridPosition pos) { throw new NoImpl(0x918ce0); }
    [Rva(0x916fd0)] public bool ContainsInfoMask(TileInfoMask infoMask) { return (m_tileInfo & infoMask)==infoMask; }
    [Rva(0x917140)] public void EnsureBlackboard() { throw new NoImpl(0x917140); }
    [Rva(0x915dd0)] public bool AssignBlackboard(string key, float value) { throw new NoImpl(0x915dd0); }
    [Rva(0x915ec0)] public bool AssignBlackboard(string key, string valueStr) { throw new NoImpl(0x915ec0); }
    [Rva(0x917a40)] public float GetBBFloatOrDefault(string key, float defaultvalue) { throw new NoImpl(0x917a40); }
    [Rva(0x91bf20)] public void RemoveBlackboardKey(string key) { throw new NoImpl(0x91bf20); }
    [Rva(0x915d30)] public void AddListener(ITileListener listener) { m_listeners.Add(listener); }
    [Rva(0x91c180)] public void RemoveListener(ITileListener listener) { m_listeners.Remove(listener);BattleController.instance.eventPool.Emit(BattleEvent.ON_TILE_LISTENER_REMOVED,this); }
    [Rva(0x9170a0)] public bool ContainsListener(ITileListener listener) { return m_listeners.Contains(listener); }
    [Rva(0x91d460)] public bool TryGetConveyorVelocityForEntity(Entity entity, out Vector2 velocity) { velocity = Vector2.zero; if (entity == null) return false; int n = m_listeners.Count; for (int i = 0; i < n; ++i) if (m_listeners[i] is IConveyorTileVelocitySource source) source.AccumulateConveyorVelocityForEntity(entity, this, ref velocity); return !MathUtil.IsZero(velocity); }
    [Rva(0x915b80)] public void AddBuildableChecker(ITileBuildableChecker checker) { throw new NoImpl(0x915b80); }
    [Rva(0x91bfa0)] public void RemoveBuildableChecker(ITileBuildableChecker checker) { throw new NoImpl(0x91bfa0); }
    [Rva(0x915b00)] public void AddBaseHeight(float offset) { throw new NoImpl(0x915b00); }
    [Rva(0x916040)] public void BindDynamicPositionDeltaProvider(TileDynamicPositionController.IDynamicPositionDeltaProvider provider) { throw new NoImpl(0x916040); }
    [Rva(0x91d8d0)] public void UnbindDynamicPositionDeltaProvider(TileDynamicPositionController.IDynamicPositionDeltaProvider provider) { throw new NoImpl(0x91d8d0); }
    [Rva(0x917b90)] public Vector3 GetDynamicPositionDelta() { return m_dynamicPositionController == null ? Vector3.zero : dynamicPositionController.dynamicPositionDelta; }
    [Rva(0x919610)] public bool IsPassable(MotionMode mode) { return ((int)m_cachedOptions.passableMask & (1<<(int)mode))>0; }
    [Rva(0x919530)] public bool IsPassableGoTo(MotionMode mode, SharedConsts.Direction direction) { return IsPassable(mode) && ((int)m_gotoDirectionalPassableMask[(int)mode] & (1<<(int)direction))>0; }
    [Rva(0x91ad30)] public void OverwriteBuildableType(BuildableType buildableType) { throw new NoImpl(0x91ad30); }
    [Rva(0x9160d0)] public bool CheckBuildable(BattleCharacterData characterData, bool spawnManually) { if(BattleUtil.ValidAndAliveOrDying(buildSlot))return buildSlot.Lock().buildCondition.CanBuildOrOverlap(this,characterData,spawnManually);return true; }
    [Rva(0x91aca0)] public void OverwriteAdvancedBuildableMask(AdvancedBuildableMask advancedBuildMask) { throw new NoImpl(0x91aca0); }
    [Rva(0x91abb0)] public void OverwriteAdvancedBuildableMask(AdvancedBuildableMask advancedBuildMask, bool isAdd, bool checkDefault) { throw new NoImpl(0x91abb0); }
    [Rva(0x91adb0)] public void OverwriteObstacleLikeMoveCost(bool flag) { throw new NoImpl(0x91adb0); }
    [Rva(0x91ae20)] public void OverwriteTokenOverlapHeight(float height) { m_tokenOverlapHeight = height; }
    [Rva(0x917b00)] public Character GetCharacter() { return buildSlot.Lock(); }
    [Rva(0x918520)] public Token GetTopToken() { foreach(var ptr in m_buildSlots)if(ptr.Lock() is Token t && t!=null)return t;return null; }
    [Rva(0x917c60)] public DoubleBufferedList<ObjectPtr<Enemy>> GetEnemies() { return m_enemies; }
    [Rva(0x917cc0)] public ReusableList<Entity> GetEntities_DISPOSE()
    {
        var list = BattleController.AllocateEntityList_DISPOSE();
        foreach (var enemy in m_enemies)
            { var e = enemy.Lock(); if (e != null) list.Add(e); }
        { var slot = buildSlot.Lock(); if (slot != null) list.Add(slot); }
        return list;
    }
    [Rva(0x9188d0)] public bool HasWalkEnemy() { foreach (var ptr in m_enemies) { var e = ptr.Lock(); if (e != null && e.changeableMotionMode == MotionMode.WALK) return true; } return false; }
    [Rva(0x91b120)] public void RefreshExtraTileGraphic(bool force) {
        if (force)
            m_extraTileGraphic.Clear();
        foreach (var ptr in m_buildSlots)
        {
            if (!ptr.isValid || m_extraTileGraphic.ContainsKey(ptr.Lock()))
                continue;
            m_extraTileGraphic.Add(ptr, System.Linq.Enumerable.ToList(ptr.Lock().GetComponentsInChildren<TileGraphic>(true)));
        }
        using (GenericListPool<ObjectPtr<Character>>.Get(out var stale))
        {
            foreach (var pair in m_extraTileGraphic)
                if (!m_buildSlots.Contains(pair.Key))
                    stale.Add(pair.Key);
            foreach (var key in stale)
                m_extraTileGraphic.Remove(key);
        }
    }
    [Rva(0x916a00)] public void ClearCharacterIfExists() { if(BattleUtil.ValidAndAlive(buildSlot))buildSlot.Lock().FinishWithNoReason();ClearCharacterInBuildSlots(null); }
    [Rva(0x916af0)] public void ClearCharacterInBuildSlots(Character character) { bool on=character==null;foreach(var ptr in m_buildSlots){if(!on){if(character!=null && character.Equals((object)ptr))on=true;continue;}if(!ptr.isValid)continue;var c=ptr.Lock();if(c!=null && c.unfinished)ptr.Lock().FinishWithNoReason();} }
    [Rva(0x916900)] public void ClearCharacterIfExistsBeforeReplace(Character character) { if(BattleUtil.ValidAndAliveOrDying(buildSlot))buildSlot.Lock().FinishWithReplace(character); }
    [Rva(0x918120)] public FixedPosition GetLocatePosition() { throw new NoImpl(0x918120); }
    [Rva(0x919970)] public void OnCharacterFinished(Character character, Entity.FinishReason reason) {
        if (m_buildSlots.Contains(character))
        {
            if (character is Token token && token.rewriteTileOptions)
            {
                bool wasHidden = isHidden;
                var advanced = m_cachedOptions.advancedBuildMask;
                var passable = m_cachedOptions.passableMask;
                var buildable = m_cachedOptions.buildableType;
                RewriteOptions(m_originOptions);
                if (!token.rewriteTileAdvancedBuildMask)
                    m_cachedOptions.advancedBuildMask = advanced;
                _OnSharedEffectVisibilityChanged(wasHidden);
                if (token.keepCurrentPassableMask)
                    m_cachedOptions.passableMask = passable;
                if (token.rewriteTileHeightType)
                {
                    m_cachedOptions.heightType = m_originOptions.heightType;
                    m_tokenOverlapHeight = 0f;
                }
                if (token.keepCurrentBuildableType)
                    m_cachedOptions.buildableType = buildable;
            }
            if (character is Trap trap)
                BattleController.instance.eventPool.Emit(BattleEvent.ON_TRAP_POST_FINISH, trap);
            OnCharacterLeave(character);
            m_buildSlots.Remove(character);
        }
        m_buildSlots.ClearInvalidElementsIfNotLoop();
    }
    [Rva(0x9196e0)] public bool LocateCharacter(Character character, bool spawnManually, bool freelyFromDeck) { if(!isHidden && character is Token token && !RefreshTileOptionsViaToken(token))return false;BeforeCharacterLocateOnTile(character,spawnManually);character.LocateOnTile(this,spawnManually,freelyFromDeck);return true; }
    [Rva(0x90eac0)] public virtual void BeforeCharacterLocateOnTile(Character character, bool spawnManually) { }
    [Rva(0x91bb60)] public void RegisterCharacter(Character character) { OnCharacterEnter(character,buildSlot.Lock());foreach(var x in m_buildSlots)if(x.isValid && x.Lock().unfinished)x.Lock().buffContainer.OnOwnerOverlapped(character);m_buildSlots.ClearInvalidElementsIfNotLoop();m_buildSlots.Add(character); }
    [Rva(0x915c20)] public void AddEnemy(Enemy enemy) { m_enemies.Add(enemy); OnEnemyEnter(enemy); }
    [Rva(0x91c040)] public void RemoveEnemy(Enemy enemy) { if(!m_enemies.Remove(enemy) && Torappu.Config.DynamicConfig.instance.enableDelayUpdateTileForEnemy)return;OnEnemyLeave(enemy); }
    [Rva(0x91cce0)] public void SetData(TileData data, GridPosition pos, Map map, MapLayer layer) { throw new NoImpl(0x91cce0); }
    [Rva(0x91d250)] public void SetMapLayer(MapLayer layer) { _mapLayer = layer; }
    [Rva(0x91c270)] public void ReplaceGraphicFromScene(IList<TileGraphic> newGraphicList) { throw new NoImpl(0x91c270); }
    [Rva(0x9165d0)] public void ClearAllGraphic() { throw new NoImpl(0x9165d0); }
    [Rva(0x91d320)] public bool Trigger() { if(isHidden||!triggerable)return false;m_triggerCnt++;OnTrigger();if(graphic!=null)graphic.OnTriggered(m_triggerCnt);return true; }
    [Rva(0x91e400)] public void _InitDefaultTransformStatus() { throw new NoImpl(0x91e400); }
    [Rva(0x91d650)] public bool TryUpdateOptions(Options newOptions, bool keepCurrentPassableMask, bool ignoreBlockAnyRoutes, bool keepCurrentBuildableType) { if (keepCurrentPassableMask)
            newOptions.passableMask = m_cachedOptions.passableMask;
        if (keepCurrentBuildableType)
            newOptions.buildableType = m_cachedOptions.buildableType;
        var mask = RewriteOptions(newOptions);
        if (Map.instance.isBatchingTileUpdate || ignoreBlockAnyRoutes || mask == 0 || Map.instance.CheckAllRoutesReachable(true))
            return true;
        bool hidden = isHidden;
        m_cachedOptions = m_originOptions;
        _OnSharedEffectVisibilityChanged(hidden);
        for (int i = 0; i < 2; i++)
            if (((int)mask & 1 << i) > 0)
                Map.instance.UpdateRoutes((MotionMode)i);
        Map.instance.UpdatePassableMap(this);
        return false; }
    [Rva(0x91d860)] public bool TryUpdateTileInfo(TileInfoMask info) { throw new NoImpl(0x91d860); }
    [Rva(0x91c930)] public void RestoreOptions() { if (m_cachedOptions.Equals(m_originOptions)) return; RewriteOptions(m_originOptions); var token = GetTopToken(); if (token != null && token.alive) RefreshTileOptionsViaToken(token); }
    [Rva(0x91b820)] public void RefreshOptionsOnly(Options option, Token token) { bool hidden = isHidden; m_cachedOptions = option; if (token != null) RefreshTileOptionsViaToken(token); _OnSharedEffectVisibilityChanged(hidden); }
    [Rva(0x91d960)] public bool VerifyOverlap(bool spawnManually) { return (!m_onlyManuallyOverlap || spawnManually) && m_enableOverlap; }
    [Rva(0x91ca70)] public MotionMask RewriteOptions(Options newOptions) { int was = (int)m_cachedOptions.passableMask, now = (int)newOptions.passableMask;
        var mask = (MotionMask)((now ^ was) & 3);
        var cost = moveCost;
        var height = m_cachedOptions.heightType;
        bool hidden = isHidden;
        m_cachedOptions = newOptions;
        _OnSharedEffectVisibilityChanged(hidden);
        if (!newOptions.forceSetHeightType)
            m_cachedOptions.heightType = height;
        if (moveCost != cost)
            mask |= (MotionMask)1;
        Map.instance.UpdatePassableMap(this);
        if (Map.instance.isBatchingTileUpdate)
        {
            Map.instance.AccumulateDirtyRoutes(mask);
            return mask;
        }
        for (int i = 0; i < 2; i++)
            if (((int)mask & 1 << i) != 0)
                Map.instance.UpdateRoutes((MotionMode)i);
        return mask; }
    [Rva(0x91afc0)] public virtual void PreprocessTileOptions(ref Options tileOptions) { }
    [Rva(0x91aea0)] public virtual void PreloadAssets() { throw new NoImpl(0x91aea0); }
    [Rva(0x91e2a0)] public void _InitCollider() { throw new NoImpl(0x91e2a0); }
    [Rva(0x91a7e0)] public virtual void OnGameStart() { throw new NoImpl(0x91a7e0); }
    [Rva(0x91a6c0)] public virtual void OnGameOver(BattleController.GameResult result) { foreach (var b in m_behaviours) b.OnGameOver(result); }
    [Rva(0x919870)] public virtual void OnCharacterEnter(Character newChar, Character oldChar) { OnEntityEnter(newChar); int count=m_listeners.Count;for(int i=0;i<count;++i)m_listeners[i]?.OnLocatedCharacterUpdate(newChar); }
    [Rva(0x919da0)] public virtual void OnCharacterLeave(Character character) {
        if (extraTileGraphic.TryGetValue(character, out var graphics))
        {
            if (graphics != null && graphics.Count > 0)
                foreach (var graphic in graphics)
                    graphic.ResetTile();
            RefreshExtraTileGraphic(false);
        }
        OnEntityLeave(character);
        int count = m_listeners.Count;
        for (int i = 0; i < count; ++i)
            m_listeners[i]?.OnLocatedCharacterUpdate(null);
    }
    [Rva(0x902130)] public virtual void OnRallyPointLikeReborn(Unit unit) { }
    [Rva(0x91a8e0)] public virtual void OnRallyPointLikeFakeDeath(Unit unit) { }
    [Rva(0x902190)] public virtual void OnTokenCategoryChanged(Token token) { }
    [Rva(0x91a0d0)] public virtual void OnEnemyEnter(Enemy enemy) { OnEntityEnter(enemy); }
    [Rva(0x91a150)] public virtual void OnEnemyLeave(Enemy enemy) { OnEntityLeave(enemy); }
    [Rva(0x91a1d0)] public virtual void OnEnemyMotionModeChanged(Enemy enemy, MotionMode oldMode, MotionMode newMode) { }
    [Rva(0x918af0)] public virtual void HoldEffect(string effectKey, Torappu.Battle.Effects.Effect effect) { m_tileEffectSpecs.Add(new TileEffectSpec(effectKey,effect));if(_setHoldEffectToEffectHolder)effect.transform.SetParent(effectHolder,true); }
    [Rva(0x9171f0)] public virtual void FinishHoldEffect() { throw new NoImpl(0x9171f0); }
    [Rva(0x9173d0)] public virtual void FinishSpecifiedHoldEffect(string key, bool finishFirst) { throw new NoImpl(0x9173d0); }
    [Rva(0x916440)] public virtual bool CheckHasHoldEffect(string effectKey) { throw new NoImpl(0x916440); }
    [Rva(0x91b940)] public bool RefreshTileOptionsViaToken(Token token) { if (!token.rewriteTileOptions)
            return true;
        var o = token.tileOptions;
        if (!token.rewriteTileAdvancedBuildMask)
            o.advancedBuildMask = m_cachedOptions.advancedBuildMask;
        if (token.rewriteTileHeightType)
        {
            m_cachedOptions.heightType = o.heightType;
            if (token.rewriteTileHeight)
                m_tokenOverlapHeight = token.rewriteHeight;
        }
        if (TryUpdateOptions(o, token.keepCurrentPassableMask, token.ignoreBlockAnyRoutes, token.keepCurrentBuildableType))
            return true;
        BattleController.instance.eventPool.Emit(BattleEvent.ON_BLOCK_ANY_ROUTES, token);
        return false; }
    [Rva(0x91a940)] public void OnTokenFinished(Token token) { throw new NoImpl(0x91a940); }
    [Rva(0x91c7c0)] public void RestoreOptionsOnlyViaToken(Token token) { throw new NoImpl(0x91c7c0); }
    [Rva(0x91a260)] public virtual void OnEntityEnter(Entity entity) { for (int i=0; i<m_behaviours.Length; ++i) m_behaviours[i].OnEntityEnter(entity); for (int i=m_listeners.Count-1; i>=0; --i) { var listener=m_listeners[i]; if (listener != null) listener.OnEntityEnter(entity); } }
    [Rva(0x91a3e0)] public virtual void OnEntityLeave(Entity entity) { for (int i=0; i<m_behaviours.Length; ++i) m_behaviours[i].OnEntityLeave(entity); for (int i=m_listeners.Count-1; i>=0; --i) { var listener=m_listeners[i]; if (listener != null) listener.OnEntityLeave(entity); } }
    [Rva(0x91aae0)] public virtual void OnTrigger() { for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnTrigger(); }
    [Rva(0x9187a0)] public void HandleMapEffect(Torappu.Battle.Effects.Effect effect) { if(effect is Torappu.Battle.Effects.MapEffect m&&m!=null)m.SetTile(this); }
    [Rva(0x917590)] public void GenerateTileEffect() { throw new NoImpl(0x917590); }
    [Rva(0x9167c0)] public void ClearAllTileEffects() { throw new NoImpl(0x9167c0); }
    [Rva(0x91df40)] public TileAppendInfo _EnsureAppendInfo(bool forceReload) { throw new NoImpl(0x91df40); }
    [Rva(0x9162a0)] public bool CheckExtraBuildable(BattleCharacterData sourceData) { foreach(var checker in m_extraBuildableCheckers) if(!checker.IsCharacterBuildableOnTile(this,sourceData))return false; return true; }
    [Rva(0x91a560)] public bool OnEntityWillBuild(Entity entity, SharedConsts.Direction direction, bool spawnManually) { var c=GetCharacter();if(c==null)return true;c.OnEntityWillOverlap(entity,direction);return (!m_onlyManuallyOverlap || spawnManually) && m_enableOverlap; }
    [Rva(0x91f0d0)] public void _SetPositionDelta(Vector3 pos) { throw new NoImpl(0x91f0d0); }
    [Rva(0x915fb0)] public void Awake() { throw new NoImpl(0x915fb0); }
    [Rva(0x91a070)] public void OnDestroy() { throw new NoImpl(0x91a070); }
    [Rva(0x91d2c0)] public void Start() { throw new NoImpl(0x91d2c0); }
    [Rva(0x915680)] public SharedEffectHandle AcquireSharedEffect(string effectKey, object holder, Entity source)
    {
        if (m_sharedEffectsDisabled || !Map.hasInstance || holder == null || string.IsNullOrEmpty(effectKey)) return default;
        if (source != null && source.TryHookEffect(effectKey, out var resolvedKey)) effectKey = resolvedKey;
        if (string.IsNullOrEmpty(effectKey)) return default;
        if (!m_sharedEffects.TryGetValue(effectKey, out var state))
        {
            state = new SharedTileEffectState(this, effectKey);
            m_sharedEffects.Add(effectKey, state);
        }
        if (!state.holders.TryGetValue(holder, out var handle))
        {
            long registration = unchecked(++state.nextRegistration);
            handle = new SharedEffectHandle(state, holder, registration);
            state.holders.Add(holder, handle);
        }
        if (state.restart || !handle.hasEffect)
        {
            if (!state.requestedBy.isValid)
            {
                state.requestedBy = handle;
                state.pendingKey = null;
            }
            _ResolveSharedEffectRequest(state);
            _QueueSharedEffect(state);
        }
        return handle;
    }
    [Rva(0x91c6c0)] public static string ResolveSharedEffectKey(string effectKey, Entity source) { return source!=null && source.TryHookEffect(effectKey,out var k)?k:effectKey; }
    [Rva(0x91ed60)] public void _RequestSharedEffect(SharedEffectHandle handle, bool restart) { throw new NoImpl(0x91ed60); }
    [Rva(0x91eeb0)] public void _ResolveSharedEffectRequest(SharedTileEffectState state)
    {
        if (!state.requestedBy.isValid)
        {
            var e = state.holders.Values.GetEnumerator();
            if (e.MoveNext()) state.requestedBy = e.Current;
            state.pendingKey = null;
        }
        if (state.pendingKey == null && state.requestedBy.isValid) state.pendingKey = state.key;
    }
    [Rva(0x91e930)] public void _QueueSharedEffect(SharedTileEffectState state)
    {
        if (state.queued || !Map.hasInstance) return;
        state.queued = true;
        Map.instance.QueueSharedTileEffect(state);
    }
    [Rva(0x91b020)] public void ReconcileSharedEffect(SharedTileEffectState state) { state.queued=false;_ReconcileSharedEffect(state);if(!state.queued){state.requestedBy=default;state.pendingKey=null;} }
    [Rva(0x91ea00)] public void _ReconcileSharedEffect(SharedTileEffectState state)
    {
        if (!state.active) return;
        bool restart = state.restart;
        state.restart = false;
        int n = state.holders.Count;
        if (n == 0)
        {
            state.active = false;
            m_sharedEffects.Remove(state.key);
        }
        var effect = state.effect.Lock();
        if (n != 0 && !isHidden && !restart && effect != null && !effect.isFinished) return;
        state.effect = default;
        _FinishSharedEffect(effect);
        if (!state.active || state.holders.Count == 0 || isHidden) return;
        _ResolveSharedEffectRequest(state);
        string key = state.pendingKey;
        ObjectPtr<Torappu.Battle.Effects.Effect> created = BattleController.instance.CreateEffect(key, this, null, 1f);
        if (!state.active || state.holders.Count == 0 || isHidden || state.pendingKey != key)
        {
            _FinishSharedEffect(created.Lock());
            return;
        }
        state.effect = created;
        if (_setHoldEffectToEffectHolder && created.isValid) created.Lock().transform.SetParent(effectHolder, true);
    }
    [Rva(0x91e1b0)] public static void _FinishSharedEffect(Torappu.Battle.Effects.Effect effect)
    {
        if (effect == null || !BattleController.hasInstance) return;
        if (effect.isFinished)
        {
            UnityEngine.Object.Destroy(effect.gameObject);
            return;
        }
        if (effect.m_isFinished) return;
        effect.m_isFinished = true;
        if (effect.m_coroutine != null)
        {
            BattleController.instance.StopCoroutine(effect.m_coroutine);
            effect.m_coroutine = null;
        }
        for (int i = 0; i < effect.m_behaviours.Length; i++) effect.m_behaviours[i].OnFinish();
        effect.OnFinish();
        MathUtil.GT(effect.delayToRecycle, 0f);
        Torappu.ObjectPool.PoolManager.Recycle(effect);
    }
    [Rva(0x91dba0)] public void _ClearSharedEffects() { throw new NoImpl(0x91dba0); }
    [Rva(0x91e770)] public void _OnSharedEffectVisibilityChanged(bool wasHidden) { if (wasHidden == isHidden)
            return;
        foreach (var state in m_sharedEffects.Values)
        {
            state.requestedBy = default;
            state.pendingKey = null;
            _QueueSharedEffect(state);
        } }
    [Rva(0x91d9f0)] public void _ClearSharedEffectVisuals() { throw new NoImpl(0x91d9f0); }
    [Rva(0x91f550)] public Tile() { throw new NoImpl(0x91f550); }

    public partial struct Options : IEquatable<Options>
    {
        public BuildableType buildableType;
        public MotionMask passableMask;
        public bool overrideObstacleLikeMoveCost;
        public AdvancedBuildableMask advancedBuildMask;
        public TileData.HeightType heightType;
        public bool forceSetHeightType;

        [Rva(0x95bd80)] public bool Equals(Options other) { throw new NoImpl(0x95bd80); }
        [Rva(0x95be00)] public override bool Equals(object obj) { throw new NoImpl(0x95be00); }
        [Rva(0x95bf00)] public override int GetHashCode() { throw new NoImpl(0x95bf00); }
    }

    public partial struct TileEffectSpec
    {
        public string verifyKey;
        public ObjectPtr<Torappu.Battle.Effects.Effect> effect;

        [Rva(0x95f1d0)] public TileEffectSpec(string key, Torappu.Battle.Effects.Effect effectInstance) : this() { verifyKey = key; }
    }

    public abstract partial class Behaviour : MonoBehaviour
    {
        public Tile tile { get; set; }
        public Blackboard blackboard
        {
            [Rva(0x94bd00)] get { return tile.blackboard; }
        }
        public Character character
        {
            [Rva(0x94bdb0)] get { return tile.buildSlot.Lock(); }
        }
        [Rva(0x94b930)] public virtual void Init(Tile tile) { this.tile = tile; }
        [Rva(0x94b8b0)] public virtual void ImportInit(Tile tile) { this.tile = tile; }
        [Rva(0x94bb30)] public virtual void OnTrigger() { }
        [Rva(0x94b9b0)] public virtual void OnEntityEnter(Entity entity) { }
        [Rva(0x94ba10)] public virtual void OnEntityLeave(Entity entity) { }
        [Rva(0x94bad0)] public virtual void OnGameStart() { }
        [Rva(0x94ba70)] public virtual void OnGameOver(BattleController.GameResult result) { }
        [Rva(0x94bbf0)] public void TrigTile() { tile.Trigger(); }
        [Rva(0x94bb90)] public virtual void PreloadAssets() { }
        [Rva(0x94bca0)] public Behaviour() {  }
    }

    public partial class TileDynamicPositionController : IUpdateable
    {
        public const float HEIGHT_CHANGED_TO_FLY_BLOCK_MOTION_MODE = 0.100000001f;
        public Vector3 m_toDelta;
        public Vector3 m_fromDelta;
        public Vector3 m_delta;
        public Vector3 m_lastDelta;
        public FP m_lastUpdateTime;
        public List<IDynamicPositionDeltaProvider> m_dynamicPositionDeltaProviders;

        public Tile tile { get; set; }
        public Vector3 dynamicPositionDelta
        {
            [Rva(0x95f070)] get { return m_delta; }
        }
        public MotionMode charMotionMode
        {
            [Rva(0x95f000)] get { return m_delta.z>0.1f?(MotionMode)1:(MotionMode)0; }
        }
        [Rva(0x95e750)] public void Init(Tile tile) { throw new NoImpl(0x95e750); }
        [Rva(0x95e6b0)] public void BindDynamicPositionDeltaProvider(IDynamicPositionDeltaProvider provider) { throw new NoImpl(0x95e6b0); }
        [Rva(0x95ed90)] public void UnbindDynamicPositionDeltaProvider(IDynamicPositionDeltaProvider provider) { throw new NoImpl(0x95ed90); }
        [Rva(0x95e850)] public void OnFixedUpdate(FP deltaTime) { throw new NoImpl(0x95e850); }
        [Rva(0x95ee30)] public TileDynamicPositionController() { throw new NoImpl(0x95ee30); }

        public partial interface IDynamicPositionDeltaProvider
        {
            Vector3 GetDynamicPositionDelta(Tile tile);
        }
    }

    public partial class DefaultTransformStatus : IEquatable<DefaultTransformStatus>
    {
        public Vector3 position;

        public virtual Type EqualityContract
        {
            [Rva(0x94dd50)] get { throw new NoImpl(0x94dd50); }
        }
        [Rva(0x94dd00)] public DefaultTransformStatus(Transform transform) { throw new NoImpl(0x94dd00); }
        [Rva(0x94daf0)] public override string ToString() { throw new NoImpl(0x94daf0); }
        [Rva(0x94da60)] public virtual bool PrintMembers(System.Text.StringBuilder builder) { throw new NoImpl(0x94da60); }
        [Rva(0x94ddd0)] public static bool operator !=(DefaultTransformStatus r1, DefaultTransformStatus r2) { throw new NoImpl(0x94ddd0); }
        [Rva(0x94ddb0)] public static bool operator ==(DefaultTransformStatus r1, DefaultTransformStatus r2) { throw new NoImpl(0x94ddb0); }
        [Rva(0x94d820)] public override int GetHashCode() { throw new NoImpl(0x94d820); }
        [Rva(0x94d5b0)] public override bool Equals(object obj) { throw new NoImpl(0x94d5b0); }
        [Rva(0x94d650)] public virtual bool Equals(DefaultTransformStatus other) { throw new NoImpl(0x94d650); }
        [Rva(0x94dc50)] public virtual DefaultTransformStatus _Clone__() { throw new NoImpl(0x94dc50); }
        [Rva(0x94dcc0)] public DefaultTransformStatus(DefaultTransformStatus original) { throw new NoImpl(0x94dcc0); }
        protected DefaultTransformStatus() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class SortedDoubleBufferedBuildSlots : DoubleBufferedList<ObjectPtr<Character>>
    {
        [Rva(0x95d5e0)] public override void Add(ObjectPtr<Character> element)
        {
            if (!element.isValid) { base.Add(element); return; }
            var character = element.Lock();
            for (int i = m_internalList.Count - 1; i >= 0; i--)
            {
                var current = m_internalList[i];
                if (!current.isValid) continue;
                if (character.buildCondition.overlapOptions.overlapPriority >= current.Lock().buildCondition.overlapOptions.overlapPriority)
                {
                    m_internalList.Insert(i + 1, element);
                    return;
                }
            }
            m_internalList.Insert(0, element);
        }
        [Rva(0x95d890)] public void ClearInvalidElementsIfNotLoop() { if(isInLoop)return;for(int i=m_internalList.Count-1;i>=0;--i)if(!m_internalList[i].isValid)m_internalList.RemoveAt(i); }
        [Rva(0x95d9c0)] public SortedDoubleBufferedBuildSlots() { throw new NoImpl(0x95d9c0); }
    }

    public sealed partial class SharedTileEffectState
    {
        public Tile tile;
        public string key;
        public Dictionary<object, SharedEffectHandle> holders;
        public ObjectPtr<Torappu.Battle.Effects.Effect> effect;
        public SharedEffectHandle requestedBy;
        public string pendingKey;
        public long nextRegistration;
        public bool active;
        public bool queued;
        public bool restart;

        [Rva(0x95d4e0)] public SharedTileEffectState(Tile tile, string key) { holders=new Dictionary<object,SharedEffectHandle>();active=true;this.tile=tile;this.key=key; }
        protected SharedTileEffectState() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial struct SharedEffectHandle
    {
        public SharedTileEffectState state;
        public object holder;
        public long registration;

        public bool isValid
        {
            [Rva(0x95d360)] get { return state!=null && state.active && state.tile!=null && state.holders.TryGetValue(holder,out var h) && h.registration==registration; }
        }
        public string effectKey
        {
            [Rva(0x95d1f0)] get { return state?.key; }
        }
        public bool hasEffect
        {
            [Rva(0x95d2c0)] get { return isValid && state.effect.isValid && !state.effect.Lock().isFinished; }
        }
        public bool hasEffectOrPending
        {
            [Rva(0x95d200)] get { if(isValid && state.effect.isValid && !state.restart)return true;return isValid && state.queued && state.requestedBy.isValid && !state.tile.isHidden; }
        }
        public string resolvedEffectKey
        {
            [Rva(0x95d430)] get { if(!isValid)return null;if(state.queued && (state.restart || !hasEffect))return state.pendingKey;return state.effect.Lock()?.effectKey; }
        }
        [Rva(0x95d1a0)] public SharedEffectHandle(SharedTileEffectState state, object holder, long registration) : this() { this.state=state;this.holder=holder;this.registration=registration; }
        [Rva(0x95d0b0)] public void Release()
        {
            if (!isValid) return;
            state.holders.Remove(holder);
            if (state.holders.Count != 0 && !state.queued) return;
            if (state.requestedBy.holder != null) state.tile._ResolveSharedEffectRequest(state);
            state.tile._QueueSharedEffect(state);
        }
        [Rva(0x95cfe0)] public void Refresh(bool restartIfUnshared) { throw new NoImpl(0x95cfe0); }
    }
}
