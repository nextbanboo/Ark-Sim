using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EnemyDB : Torappu.DB.ConstTable<EnemyDatabase, EnemyDB>
{
    public const string ENEMYDB_SINGLE_FILE_PATH = "ExternalTools/TorappuEnemyDataBase";

    [Rva(0x205af10)] public bool TryGet(string id, int level, out LevelData.EnemyData output) { throw new NoImpl(0x205af10); }
    [Rva(0x205ace0)] public bool TryGet(LevelData.EnemyDataDbReference dbRef, out LevelData.EnemyData output) { throw new NoImpl(0x205ace0); }
    [Rva(0x205a780)] public string GetEnemyName(string enemyId) { throw new NoImpl(0x205a780); }
    [Rva(0x205a930)] public bool TryGetHandbookEnemyData(string id, int level, out InternalEnemyHBData output) { throw new NoImpl(0x205a930); }
    [Rva(0x205aa90)] public bool TryGetHandbookEnemyData(LevelData.EnemyDataDbReference dbRef, out InternalEnemyHBData output, out bool isSp) { throw new NoImpl(0x205aa90); }
    [Rva(0x205afe0)] public InternalEnemyHBData _ComputeEnemyHBData(LevelData.EnemyData enemyData, EnemyDatabase.EnemyData levelData, out bool isOverwritten) { throw new NoImpl(0x205afe0); }
    [Rva(0x205bfb0)] public EnemyDB() { throw new NoImpl(0x205bfb0); }
}
