using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ExtraBattleLogDB : Torappu.DB.SimpleKVTable<ExtraBattleLogData, ExtraBattleLogDB>
{
    public List<ExtraBattleLogData> m_allTaskLoggers;

    [Rva(0xb745d0)] [Visual] public override void OnInit() { }
    [Rva(0xb744f0)] [Visual] public int GetTypeTaskCount(int type) { return default; }
    [Rva(0xb74130)] [Visual] public string GetTaskLogStr(ExtraLogType logType, int index) { return default; }
    [Rva(0xb73620)] [Visual] public void FetchLoggerIds(List<int> ids, ExtraLogType logType, string sourceId) { }
    [Rva(0xb737c0)] [Visual] public void FetchLoggerIds(List<int> ids, ExtraLogType logType, string sourceId, string sourceMode, string abilityName) { }
    [Rva(0xb73ec0)] [Visual] public void FetchLoggerIds(List<int> ids, ExtraLogType logType, string sourceId, string sourceMode, string projectileName, string abilityName) { }
    [Rva(0xb739e0)] [Visual] public void FetchLoggerIds(List<int> ids, ExtraLogType logType, string sourceId, string sourceMode, string enemyId, List<string> enemyTag, string enemyApplyWay, string projectileName, string abilityName, string enemyLevelType) { }
    [Rva(0xb74990)] [Visual] public ExtraBattleLogDB() { }
}
