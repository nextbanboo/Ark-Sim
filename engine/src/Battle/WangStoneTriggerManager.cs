using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class WangStoneTriggerManager : GlobalEnvSystem.EnvManager
{
    public const string IS_ROW_BB = "is_row";
    public const string IS_COL_BB = "is_col";
    public const string EXPLODE_SKILL_2 = "skill_2_explode";
    public const string EXPLODE_SKILL_3 = "skill_3_explode";
    public const string EXPLODE_SKILL_1 = "skill_1_explode";
    public string _triggeredStatus;
    public string _triggeredEffectShowStatus;
    public uint _stoneBuildDelay;
    public uint _tokenStoneExplodeDelay;
    public uint _projectileStoneExplodeDelay;
    public string _validStoneId;
    public string _triggeredLineEffectKey;
    public List<GridPosition> m_rowCandidates;
    public List<GridPosition> m_colCandidates;
    public List<StoneInfo> m_tmpTriggeredStone;
    public List<StoneInfo> m_tmpRowTriggeredStone;
    public List<StoneInfo> m_tmpColTriggeredStone;
    public List<StoneTriggerMap> m_stoneTriggerMaps;

    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x892db0)] get { throw new NoImpl(0x892db0); }
    }
    [Rva(0x88ef00)] public override void Init(GlobalEnvSystem system) { throw new NoImpl(0x88ef00); }
    [Rva(0x88f030)] public override void OnEnvDestroy() { throw new NoImpl(0x88f030); }
    [Rva(0x88f860)] public override void OnTrigger(object param) { if (param is not EnvEvent e || e.entity == null)
            return;
        if (!e.eventBlackboard.TryGetInt("row", out int row) || !e.eventBlackboard.TryGetInt("col", out int col))
            return;
        StoneTriggerMap map;
        if (e.eventName == EXPLODE_SKILL_1)
        {
            if (!_TryGetStoneMap(StoneType.SKILL_1, out map))
                return;
        }
        else if (e.eventName == EXPLODE_SKILL_2)
        {
            if (!_TryGetStoneMap(StoneType.SKILL_2, out map))
                return;
            if (CollectionExtensions.TrySafeGet(map.stoneTriggerDirectionMap, row, out var dirs) && CollectionExtensions.TrySafeGet(dirs, col, out var dir))
            {
                e.eventBlackboard.Assign(IS_ROW_BB, (float)dir.Key);
                e.eventBlackboard.Assign(IS_COL_BB, (float)dir.Value);
            }
        }
        else if (e.eventName != EXPLODE_SKILL_3 || !_TryGetStoneMap(StoneType.SKILL_3, out map))
            return;
        if (CollectionExtensions.TrySafeGet(map.stoneStackCntMap, row, out var cnts) && CollectionExtensions.TrySafeGet(cnts, col, out int cnt))
            e.eventBlackboard.Assign("cnt", (float)cnt); }
    [Rva(0x88f1a0)] public override void OnTick(FP deltaTime)
    {
        base.OnTick(deltaTime);
        uint frame = BattleController.fixedFrameCnt;
        foreach (var map in m_stoneTriggerMaps)
        {
            var requests = map.buildStoneRequests;
            for (int i = (requests?.Count ?? 0) - 1; i >= 0; --i)
            {
                var request = map.buildStoneRequests[i];
                if (request.buildFrame > (FP)(long)frame) break;
                if (!request.ctrlAbility.isValid)
                {
                    requests.RemoveAt(i);
                    continue;
                }
                if (request.ctrlAbility.Lock().BuildStone(request, out bool usedUp, out bool posUsedUp))
                {
                    if (!request.isFreeBuild) --request.extraBuildCnt;
                    if (request.extraBuildCnt < 1) requests.RemoveAt(i);
                    else request.buildFrame += (FP)(long)_stoneBuildDelay;
                    request.isFreeBuild = false;
                }
                else if (posUsedUp || usedUp)
                {
                    request.ctrlAbility.Lock().RemoveBuildRequest(request);
                    requests.RemoveAt(i);
                }
            }
            var compare = __c.__9__28_0 ??= new Comparison<BuildStoneRequest>(__c.__9._OnTick_b__28_0);
            for (int end = requests.Count - 1; end > 0; --end)
            {
                for (int i = 0; i < end; ++i)
                {
                    if (compare(requests[i], requests[i + 1]) <= 0) continue;
                    var first = requests[i];
                    requests[i] = requests[i + 1];
                    requests[i + 1] = first;
                }
            }
        }
        foreach (var map in m_stoneTriggerMaps)
        {
            for (int i = (map.explodedStoneCache?.Count ?? 0) - 1; i >= 0; --i)
            {
                var entry = map.explodedStoneCache[i];
                if (entry.finishFrame > (FP)(long)frame) break;
                if (_DoStoneExplode(entry.stoneInfo)) map.explodedStoneCache.RemoveAt(i);
                else map.ClearExplodedStones(entry.stoneInfo.pos);
            }
        }
    }
    [Rva(0x8903e0)] public void _ClearTmpData() { m_rowCandidates.Clear(); m_colCandidates.Clear(); m_tmpTriggeredStone.Clear(); m_tmpColTriggeredStone.Clear(); m_tmpRowTriggeredStone.Clear(); }
    [Rva(0x8912d0)] public void _OnUnitBorn(object arg)
    {
        var character = arg as Character;
        if (character == null) return;
        bool isStone = _CheckIsValidStone(character.id);
        var type = (StoneType)character.data.mainSkillIndex;
        foreach (var map in m_stoneTriggerMaps) map.UpdateStoneMap(character, isStone, type);
        if (!isStone || !_TryGetStoneMap(type, out var stoneMap)) return;
        if (!stoneMap.stoneDict.ContainsKey(character.gridPosition)) return;
        _TryTriggerStones(stoneMap.stoneDict[character.gridPosition], stoneMap);
    }
    [Rva(0x890340)] public bool _CheckIsValidStone(string id)
    {
        return !string.IsNullOrEmpty(id) && _validStoneId == id;
    }
    [Rva(0x891e10)] public void _TryTriggerStones(StoneInfo newStone, StoneTriggerMap stoneMap) { if (_CollectTmpTiles(newStone, stoneMap))
        {
            int row = m_tmpRowTriggeredStone.Count > 1 ? m_tmpRowTriggeredStone.Count : 0, col = m_tmpColTriggeredStone.Count > 1 ? m_tmpColTriggeredStone.Count : 0;
            newStone.isTriggered = true;
            stoneMap.explodedStoneCache.Add(new ExplodedStoneInfo { stoneInfo = newStone, finishFrame = (FP)(long)((newStone.isToken ? _tokenStoneExplodeDelay : _projectileStoneExplodeDelay) + BattleController.fixedFrameCnt) });
            stoneMap.UpdateStoneTriggerCnt(newStone.pos, Math.Max(row, col), row, col);
            if (newStone.isToken)
                system.OnEnvChanged(newStone.token.Lock(), _triggeredEffectShowStatus, null);
            else
                foreach (var ptr in newStone.projectiles)
                    if (ptr.isValid && (int)ptr.Lock().type != 2 && ptr.Lock().TryGetComponent<Torappu.Battle.Projectiles.WangStoneHitBehaviour>(out var hit))
                        hit.PlayStoneTriggeredEffect();
            _UpdateStoneTriggeredData(stoneMap.stoneType, newStone.pos, m_tmpRowTriggeredStone, row, true, stoneMap);
            _UpdateStoneTriggeredData(stoneMap.stoneType, newStone.pos, m_tmpColTriggeredStone, col, false, stoneMap);
            _PlayTriggeredLineEffect(newStone, m_tmpRowTriggeredStone);
            _PlayTriggeredLineEffect(newStone, m_tmpColTriggeredStone);
            CollectionExtensions.StableBubbleSort(stoneMap.explodedStoneCache, __c.__9__32_0 ??= __c.__9.__TryTriggerStones_b__32_0, -1);
        }
        _ClearTmpData(); }
    [Rva(0x8917a0)] public void _PlayTriggeredLineEffect(StoneInfo oriStone, List<StoneInfo> tmpExplodedStone) { if (string.IsNullOrEmpty(_triggeredLineEffectKey) || (tmpExplodedStone?.Count ?? 0) < 2)
            return;
        BObject at = oriStone.isToken ? oriStone.token.Lock() : oriStone.projectiles[0].Lock();
        Entity source = oriStone.isToken ? oriStone.token.Lock() : oriStone.projectiles[0].Lock().ability.owner;
        BattleController.instance.CreateEffect(_triggeredLineEffectKey, (ILocatable)at, source, 1f); /* the rest only places both ends of the line on the first and last piece */ }
    [Rva(0x892420)] public void _UpdateStoneTriggeredData(StoneType type, GridPosition oriPos, List<StoneInfo> tmpExplodedStone, int triggeredCnt, bool isRow, StoneTriggerMap stoneMap) { if (tmpExplodedStone == null)
            return;
        foreach (var stone in tmpExplodedStone)
        {
            if (oriPos == stone.pos)
                continue;
            stoneMap.UpdateStoneTriggerCnt(stone.pos, triggeredCnt, isRow ? triggeredCnt : 0, isRow ? 0 : triggeredCnt);
            if (stone.isToken)
            {
                if (!BattleUtil.ValidAndAlive(stone.token) || stone.isTriggered)
                    continue;
                stone.isTriggered = true;
                stoneMap.explodedStoneCache.Add(new ExplodedStoneInfo { stoneInfo = stone, finishFrame = (FP)(long)(BattleController.fixedFrameCnt + _tokenStoneExplodeDelay) });
                system.OnEnvChanged(stone.token.Lock(), _triggeredEffectShowStatus, null);
                continue;
            }
            foreach (var ptr in stone.projectiles)
            {
                if (!ptr.isValid || (int)ptr.Lock().type == 2 || !ptr.Lock().TryGetComponent<Torappu.Battle.Projectiles.WangStoneHitBehaviour>(out var hit) || stone.isTriggered)
                    continue;
                stone.isTriggered = true;
                stoneMap.explodedStoneCache.Add(new ExplodedStoneInfo { stoneInfo = stone, finishFrame = (FP)(long)(_projectileStoneExplodeDelay + BattleController.fixedFrameCnt) });
                hit.PlayStoneTriggeredEffect();
            }
        } }
    [Rva(0x890d30)] public bool _DoStoneExplode(StoneInfo stoneInfo) { if (stoneInfo.isToken)
        {
            if (BattleUtil.ValidAndAlive(stoneInfo.token))
                system.OnEnvChanged(stoneInfo.token.Lock(), _triggeredStatus, null);
            return true;
        }
        bool any = false;
        foreach (var ptr in stoneInfo.projectiles)
            if (ptr.isValid && (int)ptr.Lock().type != 2 && ptr.Lock().TryGetComponent<Torappu.Battle.Projectiles.WangStoneHitBehaviour>(out var hit))
            {
                hit.SetStoneTriggered();
                any = true;
            }
        return any; }
    [Rva(0x890500)] public bool _CollectTmpTiles(StoneInfo oriStone, StoneTriggerMap stoneMap) { if (oriStone == null)
            return false;
        foreach (var (pos, _) in stoneMap.stoneDict)
        {
            if (oriStone.pos == pos)
                continue;
            if (pos.row == oriStone.pos.row)
                m_rowCandidates.Add(pos);
            else if (pos.col == oriStone.pos.col)
                m_colCandidates.Add(pos);
        }
        _FilterContinuousCharacters(m_rowCandidates, oriStone.pos, true);
        _FilterContinuousCharacters(m_colCandidates, oriStone.pos, false);
        m_tmpTriggeredStone.Clear();
        m_tmpRowTriggeredStone.Clear();
        m_tmpColTriggeredStone.Clear();
        bool any = _CollectTriggeredStones(oriStone.pos, m_rowCandidates, true, stoneMap) | _CollectTriggeredStones(oriStone.pos, m_colCandidates, false, stoneMap);
        if (any)
            m_tmpTriggeredStone.Add(oriStone);
        return any; }
    [Rva(0x891000)] public void _FilterContinuousCharacters(List<GridPosition> candidates, GridPosition oriPos, bool isRow) { if (candidates == null || candidates.Count == 0)
            return;
        candidates.Add(oriPos);
        candidates.Sort((a, b) => isRow ? a.col.CompareTo(b.col) : a.row.CompareTo(b.row));
        int At(int i) => isRow ? candidates[i].col : candidates[i].row;
        int first = candidates.IndexOf(oriPos), last = first;
        while (first > 0 && At(first) - At(first - 1) == 1)
            first--;
        while (last < candidates.Count - 1 && At(last + 1) - At(last) == 1)
            last++;
        if (last < candidates.Count - 1)
            candidates.RemoveRange(last + 1, candidates.Count - last - 1);
        if (first > 0)
            candidates.RemoveRange(0, first); }
    [Rva(0x890890)] public bool _CollectTriggeredStones(GridPosition oriPos, List<GridPosition> candidates, bool isRow, StoneTriggerMap stoneMap) { bool any = false;
        foreach (var pos in candidates)
        {
            if (!stoneMap.stoneDict.TryGetValue(pos, out var stone))
                continue;
            (isRow ? m_tmpRowTriggeredStone : m_tmpColTriggeredStone).Add(stone);
            if (oriPos == pos)
                continue;
            m_tmpTriggeredStone.Add(stone);
            any = true;
        }
        return any; }
    [Rva(0x890bc0)] public bool _CollectTriggeredStones(GridPosition oriPos, GridPosition candidate, bool isRow, StoneTriggerMap stoneMap) { throw new NoImpl(0x890bc0); }
    [Rva(0x891610)] public void _OnUnitFinish(object arg)
    {
        var character = arg as Character;
        if (character == null || !_CheckIsValidStone(character.id)) return;
        if (_TryGetStoneMap((StoneType)character.data.mainSkillIndex, out var map))
            map.ClearExplodedStones(character.gridPosition);
    }
    [Rva(0x891cc0)] public bool _TryGetStoneMap(StoneType stoneType, out StoneTriggerMap stoneMap) { stoneMap = m_stoneTriggerMaps.Find(m => m.stoneType == stoneType); return stoneMap != null; }
    [Rva(0x88ec00)] public bool CheckStoneMarkable(GridPosition pos)
    {
        foreach (var map in m_stoneTriggerMaps)
            if (map.stoneDict.ContainsKey(pos)) return false;
        return true;
    }
    [Rva(0x88e680)] public void AddBuildStoneSequence(StoneType stoneType, GridPosition centerPos, Torappu.Battle.Abilities.WangVisualStoneCtrlAbility ctrlAbility, int extraBuildCnt) { if (ctrlAbility == null || !_TryGetStoneMap(stoneType, out var map))
            return;
        map.buildStoneRequests.Add(new BuildStoneRequest { centerPos = centerPos, buildFrame = (FP)(long)(_stoneBuildDelay + BattleController.fixedFrameCnt), ctrlAbility = ctrlAbility, extraBuildCnt = extraBuildCnt, isFreeBuild = true });
        CollectionExtensions.StableBubbleSort(map.buildStoneRequests, __c.__9__43_0 ??= __c.__9._AddBuildStoneSequence_b__43_0, -1); }
    [Rva(0x88fdf0)] public void RemoveBuildStoneSequence(StoneType stoneType, Torappu.Battle.Abilities.WangVisualStoneCtrlAbility ctrlAbility) { if (ctrlAbility == null || !_TryGetStoneMap(stoneType, out var map)) return; map.buildStoneRequests.RemoveAll(r => r.ctrlAbility.Lock() == ctrlAbility); }
    [Rva(0x88ff90)] public bool TryMarkVisualStone(StoneType stoneType, GridPosition pos, Torappu.Battle.Abilities.WangVisualStoneMarkAbility holderAbility) { if (holderAbility == null || !CheckStoneMarkable(pos) || !map.TryGetTile(pos, out var tile) || tile.GetCharacter() != null || !_TryGetStoneMap(stoneType, out var stones))
            return false;
        stones.UpdateStoneMap(new StoneInfo { pos = pos, isToken = false, token = (Character)null, holderAbility = holderAbility, projectiles = new List<ObjectPtr<Projectile>>() });
        return true; }
    [Rva(0x88e9a0)] public void AddMarkProjectile(StoneType stoneType, GridPosition pos, Projectile projectile, Projectile fakeProjectile) { if (!_TryGetStoneMap(stoneType, out var map) || !map.stoneDict.ContainsKey(pos) || map.stoneDict[pos].isToken)
            return;
        var stone = map.stoneDict[pos];
        stone.projectiles.Add(projectile);
        if (fakeProjectile != null)
            stone.projectiles.Add(fakeProjectile);
        _TryTriggerStones(map.stoneDict[pos], map); }
    [Rva(0x88eda0)] public void ClearMark(StoneType stoneType, GridPosition pos) { if (_TryGetStoneMap(stoneType, out var map)) map.ClearExplodedStones(pos); }
    [Rva(0x88ee60)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0x88ee60); }
    [Rva(0x892b20)] public WangStoneTriggerManager() { throw new NoImpl(0x892b20); }

    public partial class StoneInfo
    {
        public bool isTriggered;
        public GridPosition pos;
        public bool isToken;
        public ObjectPtr<Character> token;
        public ObjectPtr<Torappu.Battle.Abilities.WangVisualStoneMarkAbility> holderAbility;
        public List<ObjectPtr<Projectile>> projectiles;

        [Rva(0x52acc0)] public StoneInfo() { }
    }

    public partial class ExplodedStoneInfo
    {
        public StoneInfo stoneInfo;
        public FP finishFrame;

        [Rva(0x52acc0)] public ExplodedStoneInfo() { }
    }

    public partial class BuildStoneRequest
    {
        public GridPosition centerPos;
        public FP buildFrame;
        public ObjectPtr<Torappu.Battle.Abilities.WangVisualStoneCtrlAbility> ctrlAbility;
        public int extraBuildCnt;
        public bool isFreeBuild;

        [Rva(0x52acc0)] public BuildStoneRequest() { }
    }

    public enum StoneType
    {
        SKILL_1 = 0,
        SKILL_2 = 1,
        SKILL_3 = 2,
        NUM = 3,
    }

    public partial class StoneTriggerMap
    {
        public StoneType stoneType;
        public Dictionary<GridPosition, StoneInfo> stoneDict;
        public List<List<int>> stoneStackCntMap;
        public List<List<KeyValuePair<int, int>>> stoneTriggerDirectionMap;
        public List<ExplodedStoneInfo> explodedStoneCache;
        public List<BuildStoneRequest> buildStoneRequests;

        [Rva(0x88b7e0)] public void OnDestroy() { throw new NoImpl(0x88b7e0); }
        [Rva(0x88b550)] public void Init() { throw new NoImpl(0x88b550); }
        [Rva(0x88b270)] public void ClearExplodedStones(GridPosition pos) { stoneDict.Remove(pos);
            explodedStoneCache.RemoveAll(e => e.stoneInfo.pos == pos);
            if (CollectionExtensions.TrySafeGet(stoneStackCntMap, pos.row, out var cnts) && CollectionExtensions.TrySafeGet(cnts, pos.col, out _))
                stoneStackCntMap[pos.row][pos.col] = -1;
            if (CollectionExtensions.TrySafeGet(stoneTriggerDirectionMap, pos.row, out var dirs) && CollectionExtensions.TrySafeGet(dirs, pos.col, out _))
                stoneTriggerDirectionMap[pos.row][pos.col] = new KeyValuePair<int, int>(0, 0); }
        [Rva(0x88be30)] public void UpdateStoneTriggerCnt(GridPosition pos, int stackCnt, int rowCnt, int colCnt) { if (CollectionExtensions.TrySafeGet(stoneStackCntMap, pos.row, out var cnts) && CollectionExtensions.TrySafeGet(cnts, pos.col, out _))
                stoneStackCntMap[pos.row][pos.col] = Math.Max(stackCnt, stoneStackCntMap[pos.row][pos.col]);
            if (CollectionExtensions.TrySafeGet(stoneTriggerDirectionMap, pos.row, out var dirs) && CollectionExtensions.TrySafeGet(dirs, pos.col, out _))
            {
                var old = stoneTriggerDirectionMap[pos.row][pos.col];
                stoneTriggerDirectionMap[pos.row][pos.col] = new KeyValuePair<int, int>(Math.Max(rowCnt, old.Key), Math.Max(colCnt, old.Value));
            } }
        [Rva(0x88baa0)] public void UpdateStoneMap(Character character, bool isStone, StoneType type)
        {
            var key = character.gridPosition;
            if (stoneDict.TryGetValue(key, out var old))
            {
                var pos = character.gridPosition;
                ClearExplodedStones(pos);
                if (!(old.isToken && BattleUtil.ValidAndAlive(old.token)) && old.holderAbility.isValid)
                    old.holderAbility.Lock().RemoveStoneMark(pos, true);
            }
            if (!isStone || stoneType != type) return;
            stoneDict[key] = new StoneInfo
            {
                pos = key,
                isToken = true,
                token = character,
                holderAbility = (Abilities.WangVisualStoneMarkAbility)null
            };
            if (stoneStackCntMap == null || (uint)key.row >= (uint)stoneStackCntMap.Count) return;
            var row = stoneStackCntMap[key.row];
            if (row == null || (uint)key.col >= (uint)row.Count) return;
            row[key.col] = 0;
        }
        [Rva(0x88b940)] public void UpdateStoneMap(StoneInfo stoneInfo) { stoneDict[stoneInfo.pos] = stoneInfo; if (CollectionExtensions.TrySafeGet(stoneStackCntMap, stoneInfo.pos.row, out var cnts) && CollectionExtensions.TrySafeGet(cnts, stoneInfo.pos.col, out _)) stoneStackCntMap[stoneInfo.pos.row][stoneInfo.pos.col] = 0; }
        [Rva(0x88c140)] public void _HandleVirtualStoneOverlap(Character character, StoneInfo stoneInfo) { throw new NoImpl(0x88c140); }
        [Rva(0x88c280)] public StoneTriggerMap() { throw new NoImpl(0x88c280); }
    }

    public sealed partial class __c
    {
        public static __c __9;
        public static Comparison<BuildStoneRequest> __9__28_0;
        public static Comparison<ExplodedStoneInfo> __9__32_0;
        public static Comparison<BuildStoneRequest> __9__43_0;

        static __c() { } // .cctor 0x88e600: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0x88e3b0)] public int _OnTick_b__28_0(BuildStoneRequest a, BuildStoneRequest b)
        {
            if (b.buildFrame < a.buildFrame) return -1;
            return a.buildFrame < b.buildFrame ? 1 : 0;
        }
        [Rva(0x88e420)] public int __TryTriggerStones_b__32_0(ExplodedStoneInfo a, ExplodedStoneInfo b) { return b.finishFrame.CompareTo(a.finishFrame); }
        [Rva(0x88e340)] public int _AddBuildStoneSequence_b__43_0(BuildStoneRequest a, BuildStoneRequest b) { return b.buildFrame.CompareTo(a.buildFrame); }
    }
}
