using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AutoChessMultiSceneHolder : IMultiSceneHolder
{
    public const string SELF_MAP_POSTFIX = "_sub_01";
    public const string HELP_MAP_POSTFIX = "_sub_02";
    public const string BOSS_MAP_POSTFIX = "_sub_03";
    public bool m_enableMultiPlayer;
    public string m_levelId;
    public List<SubSceneData> m_subSceneDatas;
    public List<int> m_assetIds;

    public bool enableViewMultiBattle
    {
        [Rva(0xb58f90)] get { return m_enableMultiPlayer; }
    }
    [Rva(0xb58e50)] public AutoChessMultiSceneHolder(string levelId, bool enableMultiPlayer) { throw new NoImpl(0xb58e50); }
    [Rva(0xb58360)] public IEnumerator DoSubSceneLoad() { throw new NoImpl(0xb58360); }
    [Rva(0xb58d80)] public IEnumerator _DoSubSceneLoad(SceneInfo sceneInfo) { throw new NoImpl(0xb58d80); }
    [Rva(0xb58410)] public IEnumerable<LevelData> GetPreloadLevelData() { throw new NoImpl(0xb58410); }
    [Rva(0xb58700)] public void ProcessMainLevelData(ref LevelData mainLevel) { }
    [Rva(0xb58760)] public void ProcessMapDataBeforeMapInit(MapData mapData) { throw new NoImpl(0xb58760); }
    [Rva(0xb584c0)] public void OnMainSceneLoaded(AsyncOperation obj) { throw new NoImpl(0xb584c0); }
    [Rva(0xb58cd0)] public IEnumerator _BindToDisposer() { throw new NoImpl(0xb58cd0); }
    [Rva(0xb581d0)] public void AcitiveScene(Torappu.Battle.AutoChess.AutoChessSceneType sceneType, bool disableOther) { throw new NoImpl(0xb581d0); }
    [Rva(0xb58b70)] public void UpdateMiscEffect(int indexOffset) { throw new NoImpl(0xb58b70); }
    protected AutoChessMultiSceneHolder() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct SceneInfo
    {
        public int sceneType;
        public int indexOffset;
        public GridPosition offset;

    }

    public partial class MultiSceneSetting
    {
        public List<SceneInfo> defaultScenes;
        public List<SceneInfo> multiPlayerScenes;

        [Rva(0xb633e0)] public MultiSceneSetting() { throw new NoImpl(0xb633e0); }
    }

    public partial class SubSceneData
    {
        public Torappu.Battle.AutoChess.AutoChessSceneType sceneType;
        public GridPosition offset;
        public int indexOffset;
        public GameObject sceneObj;
        public GameObject screenEffect;

        [Rva(0xb670d0)] public SubSceneData() { }
    }
}
