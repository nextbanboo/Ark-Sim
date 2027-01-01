using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class LevelScriptDataMap
{
    public Dictionary<string, List<string>> levelScriptDataCharacterDict;
    public Dictionary<string, List<string>> levelScriptDataEnemyDict;
    public Dictionary<string, List<string>> levelScriptDataLevelDict;
    public Dictionary<string, List<string>> levelScriptDataGameModeDict;
    public List<string> levelScriptDataMiscList;

    [Rva(0xb77b50)] public void GatherLevelScriptDataByCharacter(string character, List<string> result) { throw new NoImpl(0xb77b50); }
    [Rva(0xb77bf0)] public void GatherLevelScriptDataByEnemy(string enemy, List<string> result) { throw new NoImpl(0xb77bf0); }
    [Rva(0xb77db0)] public void GatherLevelScriptDataByLevel(string level, List<string> result) { throw new NoImpl(0xb77db0); }
    [Rva(0xb77c90)] public void GatherLevelScriptDataByGameMode(GameModeMeta.GameModeType gameMode, List<string> result) { throw new NoImpl(0xb77c90); }
    [Rva(0xb77d20)] public void GatherLevelScriptDataByKey(string key, List<string> result) { throw new NoImpl(0xb77d20); }
    [Rva(0xb77e90)] public LevelScriptDataMap() { throw new NoImpl(0xb77e90); }
}
