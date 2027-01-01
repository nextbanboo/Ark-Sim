using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AutoChessBattleMiscConfig
{
    public ListDict<string, string> idleEffectMap;
    public Dictionary<string, string> defaultAnimMap;
    public Dictionary<string, int> forceUseModeIds;
    public BuffData enemyPreviewBuff;
    public string mlyssWtrmanTransformBuff;
    public EffectConfig effectConfig;
    public Torappu.Battle.AutoChess.AutoChessTutorialManager.AutoChessTutorialManagerConfig tutorialManagerCfg;
    public Torappu.Battle.AutoChess.AutoChessMapAreaManager.MapSettings mapSettings;
    public Torappu.Battle.AutoChess.AutoChessCameraPlugin.CameraSettings cameraSettings;
    public Torappu.Battle.AutoChessMultiSceneHolder.MultiSceneSetting sceneSettings;
    public GridPosition emotionalChessOffset;
    public Vector2 emotionalChessSpIdleWaitTime;
    public List<int> bondCheerLevels;

    [Rva(0x1acad70)] public AutoChessBattleMiscConfig() { throw new NoImpl(0x1acad70); }

    public partial class EffectConfig
    {
        public string goldenEffectId;
        public string buildableTileHintEffect;
        public string maskEffectWhenGainChess;
        public string deckRegionEffect;
        public string tempChessRegionClearWarningEffect;
        public string garrisonHintEffect;
        public string chessUpgradeHintEffect;
        public string equipComboHintEffect;
        public Dictionary<string, List<string>> equipCntEffect;
        public List<string> preloadEffects;

        [Rva(0x52acc0)] public EffectConfig() { }
    }
}
