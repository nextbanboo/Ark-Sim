using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MagicCircuitController : MapController
{
    public const float EFFECT_EDGE_ON_TILE = 0.300000012f;
    public const float EFFECT_TAILEDGE_ON_TILE_BLOCK = 0.5f;
    public const float EFFECT_TAILEDGE_ON_TILE_NOBLOCK = 80f;
    public const float EFFECT_HEIGHT_ON_HIGHLAND = 0.0500000007f;
    public const string effectDefaultKey = "trap_028_Leithanien_line_01";
    public Dictionary<ObjectPtr<Character>, int> m_magicCircuitCharacterStatus;
    public Dictionary<ObjectPtr<Enemy>, int> m_magicCircuitEnemyStatus;
    public List<MagicCircuitRoute> m_routes;
    public MagicCircuitTiles2D m_Tiles;
    public CoroutineId m_tileCheckCoroutine;
    public CoroutineId m_characterCheckCoroutine;
    public CoroutineId m_enemyCheckCoroutine;
    public Dictionary<Character, bool> m_magicCircuitSpAffectCharacters;

    public MagicCircuitTiles2D magicTiles
    {
        [Rva(0x776580)] get { return m_Tiles; }
    }
    [Rva(0x773660)] public void OnTileEnterRoute(Tile tile, SharedConsts.Direction dir) { throw new NoImpl(0x773660); }
    [Rva(0x773990)] public void OnTileLeaveRoute(Tile tile, SharedConsts.Direction dir) { throw new NoImpl(0x773990); }
    [Rva(0x772b80)] public void OnCharacterEnterRoute(Character character) { throw new NoImpl(0x772b80); }
    [Rva(0x772d20)] public void OnCharacterLeaveRoute(Character character) { throw new NoImpl(0x772d20); }
    [Rva(0x772ec0)] public void OnEnemyEnterRoute(Enemy enemy) { throw new NoImpl(0x772ec0); }
    [Rva(0x773060)] public void OnEnemyLeaveRoute(Enemy enemy) { throw new NoImpl(0x773060); }
    [Rva(0x773540)] public void OnReallyTileEnterRoute(MagicCircuitTile tile) { throw new NoImpl(0x773540); }
    [Rva(0x7735d0)] public void OnReallyTileLeaveRoute(MagicCircuitTile tile) { throw new NoImpl(0x7735d0); }
    [Rva(0x773200)] public void OnReallyCharacterEnterRoute(ObjectPtr<Character> character) { throw new NoImpl(0x773200); }
    [Rva(0x7732d0)] public void OnReallyCharacterLeaveRoute(ObjectPtr<Character> character) { throw new NoImpl(0x7732d0); }
    [Rva(0x7733a0)] public void OnReallyEnemyEnterRoute(ObjectPtr<Enemy> enemy) { throw new NoImpl(0x7733a0); }
    [Rva(0x773470)] public void OnReallyEnemyLeaveRoute(ObjectPtr<Enemy> enemy) { throw new NoImpl(0x773470); }
    [Rva(0x776060)] public MagicCircuitController() { throw new NoImpl(0x776060); }
    [Rva(0x7727e0)] public override void Init(Map map) { throw new NoImpl(0x7727e0); }
    [Rva(0x7726f0)] public void InitParams() { throw new NoImpl(0x7726f0); }
    [Rva(0x774960)] public override void Reset() { throw new NoImpl(0x774960); }
    [Rva(0x775eb0)] public void _StartTileCheckInRoute() { throw new NoImpl(0x775eb0); }
    [Rva(0x775b50)] public void _StartCharacterCheckInRoute() { throw new NoImpl(0x775b50); }
    [Rva(0x775d00)] public void _StartEnemyCheckInRoute() { throw new NoImpl(0x775d00); }
    [Rva(0x775640)] public IEnumerator _CkeckTileInRoute() { throw new NoImpl(0x775640); }
    [Rva(0x7754e0)] public IEnumerator _CkeckCharacterInRoute() { throw new NoImpl(0x7754e0); }
    [Rva(0x775590)] public IEnumerator _CkeckEnemyInRoute() { throw new NoImpl(0x775590); }
    [Rva(0x772a20)] public bool IsMagicCiruitAffect(Character character) { throw new NoImpl(0x772a20); }
    [Rva(0x772ae0)] public bool IsMagicCiruitSpAffect(Character character) { throw new NoImpl(0x772ae0); }
    [Rva(0x775440)] public bool _CanCharacterChangeRouteDir(Character character) { throw new NoImpl(0x775440); }
    [Rva(0x772430)] public bool GetMagicCiruitNextDir(Character character, ref SharedConsts.Direction curDir) { throw new NoImpl(0x772430); }
    [Rva(0x774220)] public void RegisterCharacterOnRoute(Character character) { throw new NoImpl(0x774220); }
    [Rva(0x774ee0)] public void UnregisterCharacterOnRoute(Character character) { throw new NoImpl(0x774ee0); }
    [Rva(0x7759e0)] public void _OnUnitFinish(object arg) { throw new NoImpl(0x7759e0); }
    [Rva(0x7758b0)] public void _OnUnitBorn(object arg) { throw new NoImpl(0x7758b0); }
    [Rva(0x7756f0)] public void _OnCharacterChanged(object arg) { throw new NoImpl(0x7756f0); }
    [Rva(0x7743d0)] public void RegisterMagicCircuitRoute(Entity target) { throw new NoImpl(0x7743d0); }
    [Rva(0x775090)] public void UnregisterMagicCircuitRoute(Tile rootTile, SharedConsts.Direction direction) { throw new NoImpl(0x775090); }
    [Rva(0x774730)] public void RegisterSpAffectCharacters(Character character, bool isTwoEntriesOnly) { throw new NoImpl(0x774730); }
    [Rva(0x775270)] public void UnregisterSpAffectCharacters(Character character) { throw new NoImpl(0x775270); }
    [Rva(0x7740e0)] public void RefreshAllRoutes() { throw new NoImpl(0x7740e0); }
    [Rva(0x773cc0)] public void RecheckAllRoutes() { throw new NoImpl(0x773cc0); }
    [Rva(0x773fa0)] public void RefreshAllRoutesEffect() { throw new NoImpl(0x773fa0); }
    [Rva(0x772220)] public List<ObjectPtr<Character>> GetCharactersInSameRoute(Character character) { throw new NoImpl(0x772220); }
    [Rva(0x771ff0)] public bool CheckCharacterInMagicCircuit(Character character) { throw new NoImpl(0x771ff0); }
    [Rva(0x772170)] public bool CheckEnemyInMagicCircuit(Enemy enemy) { throw new NoImpl(0x772170); }
    [Rva(0x774c80)] public void SetMagicTileObstacle(Entity source, Tile tile, bool isObstacle) { throw new NoImpl(0x774c80); }
    [Rva(0x7728f0)] public bool IsMagicCircuitTile(Tile tile) { throw new NoImpl(0x7728f0); }

    public partial class MagicCircuitTile : ITileListener
    {
        public bool isEnabled;
        public MagicCircuitController m_controller;
        public Tile tile;
        public ListSet<ObjectPtr<Entity>> m_obstacleTarget;

        public bool isObstacle
        {
            [Rva(0x779f50)] get { throw new NoImpl(0x779f50); }
        }
        [Rva(0x779d20)] public void SetIsObstacle(Entity entity, bool isObstacle) { throw new NoImpl(0x779d20); }
        [Rva(0x779e50)] public MagicCircuitTile(MagicCircuitController _controller, Tile _tile) { throw new NoImpl(0x779e50); }
        [Rva(0x779cc0)] public void OnLocatedCharacterUpdate(Character character) { }
        [Rva(0x779a00)] public void OnEntityEnter(Entity entity) { throw new NoImpl(0x779a00); }
        [Rva(0x779b60)] public void OnEntityLeave(Entity entity) { throw new NoImpl(0x779b60); }
        protected MagicCircuitTile() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class MagicCircuitRouteEffect
    {
        public Torappu.Battle.Effects.Effect effect;
        public List<Vector3> positions;
        public LineRenderer[] m_lineRenderers;

        public LineRenderer[] lineRenderers
        {
            [Rva(0x776940)] get { throw new NoImpl(0x776940); }
        }
        [Rva(0x7767b0)] public MagicCircuitRouteEffect(string _effectKey, Entity _source, List<Vector3> _positions) { throw new NoImpl(0x7767b0); }
        [Rva(0x7765e0)] public void UpdateSelf() { throw new NoImpl(0x7765e0); }
        protected MagicCircuitRouteEffect() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class MagicCircuitRoute
    {
        public Tile m_rootTile;
        public SharedConsts.Direction m_rootDir;
        public List<KeyValuePair<Tile, SharedConsts.Direction>> m_leafTiles;
        public List<ObjectPtr<Character>> m_locatedCharacters;
        public MagicCircuitController m_controller;
        public Dictionary<Tile, Tile> m_leafTilesDict;
        public Entity m_rootTarget;
        public MagicCircuitRouteEffect m_routeEffect;
        public List<Vector3> m_effectPositions;

        public MagicCircuitRouteEffect routeEffect
        {
            [Rva(0x7797d0)] get { throw new NoImpl(0x7797d0); }
        }
        [Rva(0x7794d0)] public MagicCircuitRoute(MagicCircuitController controller, Entity target) { throw new NoImpl(0x7794d0); }
        [Rva(0x776bf0)] public bool IsSameRoute(Tile tile, SharedConsts.Direction dir) { throw new NoImpl(0x776bf0); }
        [Rva(0x7769f0)] public bool ContainsTarget(Character character) { throw new NoImpl(0x7769f0); }
        [Rva(0x776b00)] public List<ObjectPtr<Character>> GetCharactersInSameRoute(Character character) { throw new NoImpl(0x776b00); }
        [Rva(0x776a70)] public void DeleteSelf() { throw new NoImpl(0x776a70); }
        [Rva(0x7781b0)] public void _GenerateLeafTiles(Tile tile, SharedConsts.Direction dir) { throw new NoImpl(0x7781b0); }
        [Rva(0x776e30)] public void RefreshEffectPositions() { throw new NoImpl(0x776e30); }
        [Rva(0x778890)] public Vector3 _GetTileEffectPosition(Tile tile, SharedConsts.Direction dir, bool isTailPosition) { throw new NoImpl(0x778890); }
        [Rva(0x777eb0)] public void _AddLeafTile(Tile tile, SharedConsts.Direction dir) { throw new NoImpl(0x777eb0); }
        [Rva(0x778730)] public Tile _GetNextTile(Tile curTile, ref SharedConsts.Direction curDir) { throw new NoImpl(0x778730); }
        [Rva(0x7785c0)] public Tile _GetNextTileNoCheck(Tile curTile, SharedConsts.Direction curDir) { throw new NoImpl(0x7785c0); }
        [Rva(0x777a70)] public bool RegisterCharacter(Character character) { throw new NoImpl(0x777a70); }
        [Rva(0x777cd0)] public bool UnregisterCharacter(Character character) { throw new NoImpl(0x777cd0); }
        [Rva(0x7775f0)] public void RefreshRoute() { throw new NoImpl(0x7775f0); }
        [Rva(0x776ca0)] public void RecheckRoute() { throw new NoImpl(0x776ca0); }
        [Rva(0x779310)] public void _RemoveLeafTilesFromSource(Tile sourceTile) { throw new NoImpl(0x779310); }
        [Rva(0x777c50)] public void RemoveLeafTilesFromSource(Tile sourceTile) { throw new NoImpl(0x777c50); }
        [Rva(0x778f90)] public void _OnRemoveLeafTile(KeyValuePair<Tile, SharedConsts.Direction> tileWithDir) { throw new NoImpl(0x778f90); }
        [Rva(0x778b70)] public void _OnCharacterEnterRoute(Character character) { throw new NoImpl(0x778b70); }
        [Rva(0x778d80)] public void _OnCharacterLeaveRoute(Character character) { throw new NoImpl(0x778d80); }
        [Rva(0x7791b0)] public void _OnTileEnterRoute(Tile tile, SharedConsts.Direction dir) { throw new NoImpl(0x7791b0); }
        [Rva(0x779260)] public void _OnTileLeaveRoute(Tile tile, SharedConsts.Direction dir) { throw new NoImpl(0x779260); }
        protected MagicCircuitRoute() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class MagicCircuitTiles2D
    {
        public int _width;
        public int _height;
        public MagicCircuitTile[] _tiles;

        public int width
        {
            [Rva(0x77a610)] get { return _width; }
        }
        public int height
        {
            [Rva(0x77a5b0)] get { return _height; }
        }
        public MagicCircuitTile this[int row, int col]
        {
            [Rva(0x77a470)] get { throw new NoImpl(0x77a470); }
            [Rva(0x77a670)] set { throw new NoImpl(0x77a670); }
        }
        public MagicCircuitTile this[GridPosition pos]
        {
            [Rva(0x77a360)] get { throw new NoImpl(0x77a360); }
            [Rva(0x77a7f0)] set { throw new NoImpl(0x77a7f0); }
        }
        [Rva(0x77a190)] public MagicCircuitTiles2D(int width, int height, MagicCircuitController controller) { throw new NoImpl(0x77a190); }
        [Rva(0x779fd0)] public bool CheckValid(GridPosition pos) { throw new NoImpl(0x779fd0); }
        [Rva(0x77a0b0)] public bool IsEdge(GridPosition pos) { throw new NoImpl(0x77a0b0); }
        protected MagicCircuitTiles2D() { } // Placeholder: for subclasses and for loading snapshots
    }
}
