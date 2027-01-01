using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexModuleData : ActArkHubModuleBaseData
{
    public Dictionary<string, ArkdexModeData> modeData;
    public Dictionary<int, ArkdexCreatureData> creatureData;
    public Dictionary<string, ArkdexAdvantageTypeData> advantageTypeData;
    public Dictionary<string, List<string>> advantageCounterMap;
    public Dictionary<int, ArkdexNpcInfoData> npcInfoData;
    public Dictionary<string, Dictionary<string, ArkdexNpcDuelStrategyData>> npcDuelStrategyData;
    public Dictionary<int, ArkdexItemEffectData> itemEffectData;
    public Dictionary<int, ArkdexTraitData> traitData;
    public Dictionary<int, string> sceneTypeMap;
    public Dictionary<int, ArkdexNpcBattleParamData> npcBattleParamData;
    public Dictionary<string, ArkdexNpcPixelData> npcPixelData;
    public Dictionary<int, ArkdexCaptureAreaData> captureAreaData;
    public ArkdexConstData dexConstData;

    public override ActArkHubModuleType moduleType
    {
        [Rva(0x841b90)] get { return ActArkHubModuleType.ARKDEX; }
    }
    [Rva(0x2373240)] public ArkdexModuleData() { throw new NoImpl(0x2373240); }
}
