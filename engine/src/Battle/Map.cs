using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Map : SingletonMonoBehaviour<Map>, ISingletonNotAutoCreate
{
    public Transform _anchorTransform;
    public Transform _tilesContainer;
    public Transform _graphicContainer;
    public Tiles2D _tiles;
    public MapData.Edge[] _blockedEdges;
    public DeathArea _deathArea;
    public MapGraphic _graphic;
    public float _tileMoveTime;
    public DG.Tweening.Ease _tileMoveEase;
    public MapData m_data;
    public MapWidget[] m_widgets;
    public bool[][,] m_passableMaps;
    public Route[] m_routes;
    public Route[] m_extraRoutes;
    public ListDict<uint, Route> m_runtimeRoutes;
    public ListDict<GridPosition, Route> m_runtimeTraceRoutes;
    public ListDict<GridPosition, Route> m_runtimeExtraRoutes;
    public RaycastHit[] m_hitResults;
    public List<IUpdateable> m_updateableTiles;
    public Queue<Tile.SharedTileEffectState> m_dirtySharedTileEffects;
    public IBattleRandom m_randomWrapper;
    public IPathFinding m_pathFinding;
    public MapThemeController m_themeController;
    public ListDict<MapTags, MapController> m_mapControllers;
    public ListDict<string, List<Tile>> m_bindKeyToTilesDict;
    public ListDict<Tile, List<Tile>> m_tileToBindingTilesDict;
    public ListDict<string, MapGraphic> m_subMapGraphics;
    public List<Tile> m_allTiles;
    public bool m_buildableDirty;
    public static string MAGICCIRCUIT_TAG;
    public List<Rect> m_mapLayerRects;
    public EnumIntStructDictionary<MapLayer, Vector3> m_mapLayerCenters;
    public Torappu.Rendering.BaseSceneEffect[] m_sceneEffects;
    public List<Tile> m_endTiles;
    public List<Tile> m_startTiles;
    public bool m_startTilesInitialized;
    public const string BLOCKED_EDGE_PREFAB = "edge";
    public const float RAYCAST_THICKNESS_HALF = 0.00499999989f;
    public static Plane s_highlandPlane;
    public static Plane s_lowlandPlane;
    public bool m_batchingTileUpdate;
    public bool m_blockingRouteUpdate;
    public MotionMask m_batchDirtyMask;

    public bool isMagicCircuitMap
    {
        [Rva(0x8fbbe0)] get { throw new NoImpl(0x8fbbe0); }
    }
    public float tileMoveTime
    {
        [Rva(0x8fc320)] get { return _tileMoveTime; }
    }
    public DG.Tweening.Ease tileMoveEase
    {
        [Rva(0x8fc2b0)] get { return _tileMoveEase; }
    }
    public List<Tile> tiles
    {
        [Rva(0x8fc450)] get { return m_allTiles; }
    }
    public List<Tile> endPosTiles
    {
        [Rva(0x8fb810)] get { throw new NoImpl(0x8fb810); }
    }
    public List<Tile> startPosTiles
    {
        [Rva(0x8fc060)] get { throw new NoImpl(0x8fc060); }
    }
    public int width
    {
        [Rva(0x8fc4d0)] get { return _tiles._width; }
    }
    public int height
    {
        [Rva(0x8fbae0)] get { return _tiles._height; }
    }
    public bool isValid
    {
        [Rva(0x8fbd10)] get { throw new NoImpl(0x8fbd10); }
    }
    public bool buildableDirty
    {
        [Rva(0x8fb290)] get { return m_buildableDirty; }
    }
    public CameraViewLevel cameraView
    {
        [Rva(0x8fb490)] get { throw new NoImpl(0x8fb490); }
    }
    public Vector3? cameraWorldPos
    {
        [Rva(0x8fb5a0)] get { throw new NoImpl(0x8fb5a0); }
    }
    public Vector3 cameraFocusPos
    {
        [Rva(0x8fb310)] get { throw new NoImpl(0x8fb310); }
    }
    public int battleAreaStartCol
    {
        [Rva(0x8fb0a0)] get { throw new NoImpl(0x8fb0a0); }
    }
    public int battleAreaEndCol
    {
        [Rva(0x8faea0)] get { throw new NoImpl(0x8faea0); }
    }
    public Transform anchorTransform
    {
        [Rva(0x8fade0)] get { return _anchorTransform == null ? transform : _anchorTransform; }
    }
    public Transform tilesContainer
    {
        [Rva(0x8fc390)] get { throw new NoImpl(0x8fc390); }
    }
    public Transform graphicContainer
    {
        [Rva(0x8fb9a0)] get { throw new NoImpl(0x8fb9a0); }
    }
    public Tile this[GridPosition pos]
    {
        [Rva(0x8fad30)] get { return _tiles[pos.row,pos.col]; }
    }
    public Tile this[int row, int col]
    {
        [Rva(0x8fac70)] get { return _tiles[row,col]; }
    }
    public MapGraphic graphic
    {
        [Rva(0x8fba60)] get { return _graphic; }
    }
    public MapThemeController themeController
    {
        [Rva(0x8fc230)] get { return m_themeController; }
    }
    public NightMapController nightMapController
    {
        [Rva(0x8fbf50)] get { throw new NoImpl(0x8fbf50); }
    }
    public MagicCircuitController magicCircuitController
    {
        [Rva(0x8fbda0)] get { throw new NoImpl(0x8fbda0); }
    }
    public IBattleRandom random
    {
        [Rva(0x8fbfe0)] get { return m_randomWrapper; }
    }
    public string mapTheme
    {
        [Rva(0x8fbe30)] get { return _graphic!=null?_graphic._mapSettings.theme:null; }
    }
    public MapData data
    {
        [Rva(0x8fb790)] get { return m_data; }
    }
    public ListDict<string, MapGraphic> subMapGraphics
    {
        [Rva(0x8fc1b0)] get { return m_subMapGraphics; }
    }
    public bool isBatchingTileUpdate
    {
        [Rva(0x8fbb60)] get { return m_batchingTileUpdate; }
    }
    [Rva(0x8f3c20)] public void Init(MapData mapData, LevelData levelData, IList<GridPosition> tilesDisallowToLocate, string themeId) { throw new NoImpl(0x8f3c20); }
    [Rva(0x8f53d0)] public void ResetSeed(int newSeed) { throw new NoImpl(0x8f53d0); }
    [Rva(0x8f5330)] public void ResetRandom(IBattleRandom battleRandom) { m_randomWrapper = battleRandom; }
    [Rva(0x8fa010)] public void _ResetCurrentTiles() { throw new NoImpl(0x8fa010); }
    [Rva(0x8f5090)] public void ResetCurrentTiles(IEnumerable<GridPosition> grids) { throw new NoImpl(0x8f5090); }
    [Rva(0x8f3b70)] public void InitRouteAndPassableMap(RouteData[] routes, RouteData[] extraRoutes) { throw new NoImpl(0x8f3b70); }
    [Rva(0x8f5780)] public void SetBuildableDirty(bool isDirty) { m_buildableDirty = isDirty; }
    [Rva(0x8efaa0)] public void ClearAllRoutes() { throw new NoImpl(0x8efaa0); }
    [Rva(0x8f4d10)] public void ReplaceAllRoutes(RouteData[] newRoutes, RouteData[] newExtraRoutes) { throw new NoImpl(0x8f4d10); }
    [Rva(0x8f6f40)] public void UpdateAllRoutes() { throw new NoImpl(0x8f6f40); }
    [Rva(0x8eec70)] public void BeginBatchTileUpdate(bool blockRouteUpdate) { throw new NoImpl(0x8eec70); }
    [Rva(0x8efc60)] public void EndBatchTileUpdate(bool updateRoutes) { throw new NoImpl(0x8efc60); }
    [Rva(0x8eeb00)] public void AccumulateDirtyRoutes(MotionMask mask) { m_batchDirtyMask|=mask; }
    [Rva(0x8f7460)] public void UpdateRoutes(MotionMode motionMode) { if(m_blockingRouteUpdate)return;m_pathFinding.ClearCache(motionMode);
foreach(var r in m_routes)if(r!=null && r.motionMode==motionMode)r.ReconstructNextMap();
if(m_extraRoutes!=null)foreach(var r in m_extraRoutes)if(r!=null && r.motionMode==motionMode)r.ReconstructNextMap();
if(m_runtimeRoutes!=null)foreach(var kv in (List<KeyValuePair<uint,Route>>)m_runtimeRoutes)if(kv.Value!=null && kv.Value.motionMode==motionMode)kv.Value.ReconstructNextMap();
if(m_runtimeTraceRoutes!=null)foreach(var kv in (List<KeyValuePair<GridPosition,Route>>)m_runtimeTraceRoutes)if(kv.Value!=null && kv.Value.motionMode==motionMode)kv.Value.ReconstructNextMap();
if(m_runtimeExtraRoutes!=null)foreach(var kv in (List<KeyValuePair<GridPosition,Route>>)m_runtimeExtraRoutes)if(kv.Value!=null && kv.Value.motionMode==motionMode)kv.Value.ReconstructNextMap(); }
    [Rva(0x8f6dc0)] public void UpdateAllRoutesOffset(Vector2 offset) { throw new NoImpl(0x8f6dc0); }
    [Rva(0x8f9a30)] public void _ProcessRoutes(Route[] routes, Vector2 offset) { throw new NoImpl(0x8f9a30); }
    public void _ProcessRoutes<T>(ListDict<T, Route> routes, Vector2 offset) { throw new NoImpl(0x0); }
    [Rva(0x8eed40)] public bool CheckAllRoutesReachable(bool avoidObstacleLike) { for(int i=0;i<m_routes.Length;i++)if(m_routes[i]!=null && !m_routes[i].CheckReachable(avoidObstacleLike,BattleOptions.REACHABLE_CHECK_IGNORE_START_TILE))return false;for(int i=0;i<CollectionExtensions.SafeCount(m_extraRoutes);i++)if(m_extraRoutes[i]!=null && !m_extraRoutes[i].CheckReachable(avoidObstacleLike,BattleOptions.REACHABLE_CHECK_IGNORE_START_TILE))return false;for(int i=0;i<CollectionExtensions.SafeCount(m_runtimeRoutes);i++){var r=((IList<KeyValuePair<uint,Route>>)m_runtimeRoutes)[i].Value;if(r!=null && !r.CheckReachable(avoidObstacleLike,BattleOptions.REACHABLE_CHECK_IGNORE_START_TILE))return false;}return true; }
    [Rva(0x8ef440)] public bool CheckReachable(MotionMode motionMode, GridPosition posFrom, GridPosition posTo, bool avoidObstacleLike) { return m_pathFinding.CheckReachable(new PathRequest { allowDiagonalMove = true, motionMode = motionMode, targetPos = posFrom }, posTo, avoidObstacleLike); }
    [Rva(0x8f1cd0)] public bool[,] GetPassableMap(MotionMode motionMode) { return m_passableMaps[(int)motionMode]; }
    [Rva(0x8ef330)] public bool CheckPassable(MotionMode motionMode, GridPosition pos) { return CheckGridValid(pos) && m_passableMaps[(int)motionMode][pos.row,pos.col]; }
    [Rva(0x8ef9f0)] public bool CheckUnpassable(MotionMode motionMode, GridPosition pos) { throw new NoImpl(0x8ef9f0); }
    [Rva(0x8ef200)] public bool CheckObstacleLikeOrUnpassable(MotionMode motionMode, GridPosition pos) { return !CheckPassable(motionMode, pos) || (motionMode == 0 && _tiles[pos.row,pos.col].isObstacleLike); }
    [Rva(0x8f7310)] public void UpdatePassableMap(Tile tile) { for (int i = 0; i < 2; i++) m_passableMaps[i][tile.row, tile.col] = tile.IsPassable((MotionMode)i); }
    [Rva(0x8f6010)] public bool TryGetInitialLOrR(GridPosition pos, out SharedConsts.Direction direction) { int left = 0, right = 0; foreach (var r in m_routes) { if (r == null) continue; int col = r.data.startPosition.col; if (col < pos.col) left++; else if (col > pos.col) right++; } if (left > 0) { if (right == 0) { direction = SharedConsts.Direction.LEFT; return true; } } else if (right > 0) { direction = SharedConsts.Direction.RIGHT; return true; } direction = SharedConsts.Direction.UP; return false; }
    [Rva(0x8f30f0)] public void ImportData(MapData mapData, BattleFactory factory, bool force, bool includeGraphic, bool updateAnchor, bool attachGraphic) { throw new NoImpl(0x8f30f0); }
    [Rva(0x8eff00)] public int FilterTiles(IDrawableRange range, Action<Tile> cb) { throw new NoImpl(0x8eff00); }
    [Rva(0x8efd30)] public int FilterTiles(IList<IDrawableRange> ranges, Action<Tile> cb) { throw new NoImpl(0x8efd30); }
    [Rva(0x8f23b0)] public float GetTileHeight(TileData.HeightType heightTile) { if(_graphic!=null)return _graphic.GetTileHeight(heightTile);if((int)heightTile==0)return 0f;if((int)heightTile==1)return 0.4f;throw new InvalidOperationException(); }
    [Rva(0x8f5bb0)] public bool TryGetCameraView(out Vector3 pos) { throw new NoImpl(0x8f5bb0); }
    [Rva(0x8ef140)] public bool CheckHasTag(string tag) { throw new NoImpl(0x8ef140); }
    [Rva(0x8f15c0)] public int GetMapLayerCount() { throw new NoImpl(0x8f15c0); }
    [Rva(0x8f86c0)] public void _InitMapLayers() { throw new NoImpl(0x8f86c0); }
    [Rva(0x8f8e80)] public void _InitSceneEffects() { throw new NoImpl(0x8f8e80); }
    [Rva(0x8efb60)] public int Comparison(Torappu.Rendering.BaseSceneEffect x, Torappu.Rendering.BaseSceneEffect y) { throw new NoImpl(0x8efb60); }
    [Rva(0x8f9b40)] public void _ProcessSpineShaderReplace(Torappu.Rendering.BaseSceneEffect sceneEffect) { throw new NoImpl(0x8f9b40); }
    [Rva(0x8f81f0)] public void _InitControllerByTags() { throw new NoImpl(0x8f81f0); }
    [Rva(0x8f7c40)] public static MapController _CreateController(MapTags tag) { throw new NoImpl(0x8f7c40); }
    [Rva(0x8f0ff0)] public Torappu.Rendering.BaseSceneEffect GetFirstSceneEffect(Predicate<Torappu.Rendering.BaseSceneEffect> predicate) { throw new NoImpl(0x8f0ff0); }
    [Rva(0x8f1430)] public Vector3 GetLayerCenters(MapLayer layer) { throw new NoImpl(0x8f1430); }
    [Rva(0x8eeb90)] public void AddTileUpdateable(IUpdateable tileItem) { throw new NoImpl(0x8eeb90); }
    [Rva(0x8f46b0)] public void QueueSharedTileEffect(Tile.SharedTileEffectState state) { m_dirtySharedTileEffects.Enqueue(state); }
    [Rva(0x8f43c0)] public void OnFixedUpdate(FP deltaTime) { for (int i = 0; i < m_updateableTiles.Count; i++) m_updateableTiles[i].OnFixedUpdate(deltaTime); int count = m_dirtySharedTileEffects.Count; for (int i = 0; i < count; i++) { var state = m_dirtySharedTileEffects.Dequeue(); if (state.tile != null) state.tile.ReconcileSharedEffect(state); } }
    [Rva(0x8f4250)] public void OnBattleFinish(object arg) { throw new NoImpl(0x8f4250); }
    [Rva(0x8f5520)] public void Reset() { throw new NoImpl(0x8f5520); }
    [Rva(0x8f9420)] public void _InitTilesAndWidgets(MapData mapData, IList<GridPosition> tilesDisallowToLocate) { throw new NoImpl(0x8f9420); }
    [Rva(0x8f8990)] public void _InitRoutesAndPassableMaps(RouteData[] routesData, RouteData[] extraRoutesData) { throw new NoImpl(0x8f8990); }
    [Rva(0x8fa250)] public bool _VerifyData(MapData mapData) { throw new NoImpl(0x8fa250); }
    [Rva(0x8f4760)] public void RefreshMeshThemeConfig() { throw new NoImpl(0x8f4760); }
    [Rva(0x8f0320)] public Route GenerateRuntimeRoute(uint key, RouteData data) { throw new NoImpl(0x8f0320); }
    [Rva(0x8f04e0)] public Route GenerateRuntimeRoute(RouteData data) { var route=new Route(data,this,m_pathFinding);route.ReconstructNextMap();return route; }
    [Rva(0x8f0220)] public Route GenerateRuntimeRoute(RouteData data, IPathFinding pathFinding) { throw new NoImpl(0x8f0220); }
    [Rva(0x8f6ce0)] public void TryRemoveRuntimeRoute(uint key) { if(m_runtimeRoutes.ContainsKey(key))m_runtimeRoutes.Remove(key); }
    [Rva(0x8f05d0)] public Route GenerateRuntimeTraceRoute(GridPosition tracePosition, MotionMode motionMode, RouteData.CheckpointData[] checkpointData) { throw new NoImpl(0x8f05d0); }
    [Rva(0x8f0050)] public Route GenerateRuntimeExtraRoute(GridPosition gridPosition, RouteData routeData) { throw new NoImpl(0x8f0050); }
    [Rva(0x8f4c60)] public bool RemoveRuntimeExtraRoute(GridPosition gridPosition) { throw new NoImpl(0x8f4c60); }
    [Rva(0x8f5810)] public bool TryCalculatePathFindingDistance(MotionMode motionMode, GridPosition targetPos, GridPosition startPos, out int distance, PathCostProfile costProfile) { return m_pathFinding.TryCalculatePathFindingDistance(new PathRequest{targetPos=targetPos,motionMode=motionMode,allowDiagonalMove=true,costProfile=costProfile},startPos,out distance); }
    [Rva(0x8f4150)] public Vector3 MapToWorldPosition(Vector2 mapPosition) { return anchorTransform.TransformPoint(new Vector3(mapPosition.x, mapPosition.y, 0f)); }
    [Rva(0x8f7b50)] public Vector2 WorldToMapPosition(Vector3 worldPosition) { return anchorTransform.InverseTransformPoint(worldPosition); }
    [Rva(0x8f4060)] public Vector3 MapToWorldPositionV3(Vector3 mapPosition) { return anchorTransform.TransformPoint(mapPosition); }
    [Rva(0x8f26d0)] public Vector3 GetTilesCenterWorldPosition(IList<GridPosition> tiles) { throw new NoImpl(0x8f26d0); }
    [Rva(0x8f6ac0)] public bool TryGetWorldPositionByGridPosition(GridPosition gridPos, out Vector3 worldPos) { if(!CheckGridValid(gridPos)){worldPos=Vector3.zero;return false;}var p=this[gridPos].mapPositionV3;worldPos=anchorTransform.TransformPoint(new Vector3(p.x,p.y,0f));return true; }
    [Rva(0x8f7980)] public GridPosition WorldToGridPosition(Vector3 worldPosition) { return GridPosition.FromVectorPosition(WorldToMapPosition(worldPosition)); }
    [Rva(0x8f5ec0)] public bool TryGetGridPosByWorldPosition(Vector3 worldPos, out GridPosition gridPos) { gridPos=GridPosition.FromVectorPosition(WorldToMapPosition(worldPos));return CheckGridValid(gridPos); }
    [Rva(0x8f7a60)] public Vector3 WorldToMapPositionV3(Vector3 worldPosition) { return anchorTransform.InverseTransformPoint(worldPosition); }
    [Rva(0x8f1f80)] public Tile GetTileByScreenPos(Vector2 screenPos, out Vector2 mapPos) { throw new NoImpl(0x8f1f80); }
    [Rva(0x8f1650)] public bool GetMapPosByScreenPos(Vector2 screenPos, out Vector2 mapPos) { throw new NoImpl(0x8f1650); }
    [Rva(0x8f3e80)] public bool IsPosOutOfScreen(Vector2 screenPos) { throw new NoImpl(0x8f3e80); }
    [Rva(0x8f2ce0)] public bool GetWorldPosByScreenPos(Vector2 screenPos, out Vector3 worldPos) { throw new NoImpl(0x8f2ce0); }
    [Rva(0x8f4ab0)] public void RegisterTileBind(string key, Tile tile) { throw new NoImpl(0x8f4ab0); }
    [Rva(0x8f9db0)] public void _ProcessTileBind() { throw new NoImpl(0x8f9db0); }
    [Rva(0x8f0b90)] public List<Tile> GetBindingTiles(Tile tile) { return m_tileToBindingTilesDict.ContainsKey(tile)?m_tileToBindingTilesDict[tile]:null; }
    [Rva(0x8ef080)] public bool CheckGridValid(GridPosition pos) { return pos.row >= 0 && pos.row < _tiles._height && pos.col >= 0 && pos.col < _tiles._width; }
    [Rva(0x8ef660)] public bool CheckTileValid(GridPosition pos) { throw new NoImpl(0x8ef660); }
    [Rva(0x8ef700)] public bool CheckTileValid(int row, int col, MapLayer mapLayer) { if(!CheckGridValid(new GridPosition(row,col)))return false;var tile=_tiles[row,col];if(mapLayer!=0 && mapLayer!=tile.mapLayer)return false;var keys=SharedConsts.TILE_INVALID_KEYS;var key=tile.tileKey;return (keys==null || !((ICollection<string>)keys).Contains(key)) && BattleController.instance.gameMode.CheckTileValid(row,col); }
    [Rva(0x8f3f70)] public bool IsStartOrEndPosTile(GridPosition pos) { throw new NoImpl(0x8f3f70); }
    [Rva(0x8f6460)] public bool TryGetTile(GridPosition pos, out Tile tile) { if (!CheckGridValid(pos)) { tile = null; return false; } tile = _tiles[pos.row,pos.col]; return true; }
    [Rva(0x8f6960)] public bool TryGetTiles(IDrawableRange range, List<Tile> updateTiles) { if(range==null)return false;foreach(var t in _tiles._tiles)if(range.CheckTargetIn(t))updateTiles.Add(t);return updateTiles.Count!=0; }
    [Rva(0x8f6570)] public bool TryGetTilesByKey(string tileKey, List<Tile> updateTiles) { throw new NoImpl(0x8f6570); }
    [Rva(0x8f6700)] public bool TryGetTilesByOrigin(IDrawableRange range, List<Tile> updateTiles) { if(range==null)return false;foreach(var tile in _tiles._tiles)if(range.CheckTargetInOriginRange(tile))updateTiles.Add(tile);return updateTiles.Count!=0; }
    [Rva(0x8f5d70)] public bool TryGetCharacterByPos(GridPosition pos, out Character character) { var t=GetTile(pos);if(t==null){character=null;return false;}character=t.GetCharacter();return character!=null; }
    [Rva(0x8f2620)] public Tile GetTile(int row, int col) { return this[row,col]; }
    [Rva(0x8f2590)] public Tile GetTile(GridPosition pos) { return this[pos]; }
    [Rva(0x8f6180)] public bool TryGetTargetBehindTile(Entity entity, out Tile tile) { throw new NoImpl(0x8f6180); }
    [Rva(0x8f5a20)] public bool TryGetAroundTileByDirection(Vector2 curMapPos, SharedConsts.Direction direction, out Tile tile) { throw new NoImpl(0x8f5a20); }
    [Rva(0x8f1e50)] public Route GetRouteOrNull(int index, bool isExtraRoute) { if (index < 0) return null; if (isExtraRoute) return index < (m_extraRoutes?.Length ?? 0) ? m_extraRoutes[index] : null; return index < m_routes.Length ? m_routes[index] : null; }
    [Rva(0x8f1d70)] public int GetRouteIndex(Route route) { throw new NoImpl(0x8f1d70); }
    [Rva(0x8f0f10)] public int GetExtraRouteIndex(Route route) { throw new NoImpl(0x8f0f10); }
    [Rva(0x8f1170)] public int GetGotoDirectionalPassableMask(GridPosition pos, MotionMode motion) { throw new NoImpl(0x8f1170); }
    public ControllerT GetMapController<ControllerT>(MapTags tag) where ControllerT : MapController { throw new NoImpl(0x0); }
    [Rva(0x8f0c80)] public Vector2 GetDirectionToGoBackFromInvalidPos(GridPosition pos) { var d=Vector2.zero;if(pos.row<0)d+=SharedConsts.FOUR_WAYS[0];else if(pos.row>=height)d+=SharedConsts.FOUR_WAYS[2];if(pos.col<0)d+=SharedConsts.FOUR_WAYS[1];else if(pos.col>=width)d+=SharedConsts.FOUR_WAYS[3];return MathUtil.NormalizeDirectionSafely(d); }
    [Rva(0x8f1790)] public GridPosition? GetNearestEndPointTile(GridPosition sourcePos, MotionMode motionMode, out Route route, bool avoidObstacleLike) { throw new NoImpl(0x8f1790); }
    [Rva(0x8f1a50)] public GridPosition? GetNearestStartPointTile(GridPosition sourcePos, MotionMode motionMode, out Route route, bool avoidObstacleLike) { throw new NoImpl(0x8f1a50); }
    [Rva(0x8f7e00)] public static GridPosition? _GetNearestPointTile(GridPosition sourcePos, MotionMode motionMode, out Route route, List<Tile> candidates, bool avoidObstacleLike) { throw new NoImpl(0x8f7e00); }
    [Rva(0x8f08c0)] public static void GetAdjacentTilesEnemies(Tile tile, List<ObjectPtr<Enemy>> enemies) { throw new NoImpl(0x8f08c0); }
    [Rva(0x8f4910)] public bool RegisterSubMapGraphics(string customKey, MapGraphic subGraphic) { throw new NoImpl(0x8f4910); }
    [Rva(0x8fa130)] public void _UpdateAnchorToCenter() { throw new NoImpl(0x8fa130); }
    [Rva(0x8f7d30)] public Tile _CreateTile(TileData tileData, BattleFactory factory) { throw new NoImpl(0x8f7d30); }
    [Rva(0x8fa650)] public Map() { throw new NoImpl(0x8fa650); }
    static Map() { } // .cctor 0x8fa4b0: static data is imported from original memory

    public partial class Tiles2D
    {
        public Tile[] _tiles;
        public int _width;
        public int _height;

        public int width
        {
            [Rva(0x52cd30)] get { return _width; }
        }
        public int height
        {
            [Rva(0x52cd50)] get { return _height; }
        }
        public Tile this[int row, int col]
        {
            [Rva(0x8fdd80)] get { if (row < 0 || row >= _height || col < 0 || col >= _width) return null; return _tiles[row * _width + col]; }
            [Rva(0x8fde20)] set { throw new NoImpl(0x8fde20); }
        }
        [Rva(0x8fdd00)] public Tiles2D(int width, int height) { throw new NoImpl(0x8fdd00); }
        [Rva(0x8fdc40)] public bool CheckValid(GridPosition pos) { throw new NoImpl(0x8fdc40); }
        [Rva(0x8fdc70)] public override string ToString() { throw new NoImpl(0x8fdc70); }
        protected Tiles2D() { } // Placeholder: for subclasses and for loading snapshots
    }
}
