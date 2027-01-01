using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3CurrentSave
{
    public List<SandboxV3CharSave> charSaves;
    public List<SandboxV3ResourceSave> resSaves;
    public List<SandboxV3PredefinedLikeSave> predefineLikeSave;
    public List<SandboxV3RoomSave> roomSave;
    public List<SandboxV3EnemyDeathSave> enemyDeathSave;
    public List<SandboxV3ImportantEnemySave> importantEnemySave;
    public List<SandboxV3ProcessorRecipeSave> processorSaves;
    public List<SandboxV3LevelRandomSave> levelRandomSaves;
    public List<SandboxV3AnimalSave> animalSaves;
    public int powerValue;
    public int decimalPowerValue;
    public int day;
    public SandboxV3MilestoneSave milestoneSave;
    public SandboxV3TaskSave taskSave;
    public List<SandboxV3SummonEnemiesSave> summonEnemiesSaves;
    public Dictionary<string, Dictionary<int, int>> relicSaves;
    public List<SandboxV3ServiceSave> serviceSaves;
    public List<string> showedPredefinedAlias;
    public int prosperity;
    public int aesthetics;
    public Dictionary<int, int> enemyDeathCountByLevel;
    public Dictionary<string, int> enemyDeathCountByTag;
    public SandboxV3ShopEntrySave shopEntryPos;

    [Rva(0x52acc0)] public PlayerSandboxV3CurrentSave() { }
}
