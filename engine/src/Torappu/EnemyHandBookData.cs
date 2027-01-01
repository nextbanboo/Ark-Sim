using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EnemyHandBookData
{
    public string enemyId;
    public string enemyIndex;
    public string[] enemyTags;
    public int sortId;
    public string name;
    public EnemyLevelType enemyLevel;
    public string description;
    public string attackType;
    public string ability;
    public bool isInvalidKilled;
    public Dictionary<string, int> overrideKillCntInfos;
    public bool hideInHandbook;
    public bool hideInStage;
    public List<Abilty> abilityList;
    public List<string> linkEnemies;
    public List<EnemyHandBookDamageType> damageType;
    public bool invisibleDetail;

    [Rva(0x246c370)] public EnemyHandBookData() { throw new NoImpl(0x246c370); }

    public enum TextFormat
    {
        NORMAL = 0,
        TITLE = 1,
        SILENCE = 2,
    }

    public partial class Abilty
    {
        public string text;
        public TextFormat textFormat;

        [Rva(0x52acc0)] public Abilty() { }
    }
}
