using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RoguelikeBattleTopicHolder : ScriptableObject
{
    public string m_rogue1;
    public string m_rogue2;
    public string m_rogue3;
    public string m_rogue4;
    public string m_rogue5;
    public string m_rogue6;
    public string m_rogue3HideUILifePoint;

    public string rogue3HideUILifePoint
    {
        [Rva(0x98d2e0)] get { return m_rogue3HideUILifePoint; }
    }
    [Rva(0x98cfe0)] public Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor(Torappu.Battle.Roguelike.RoguelikeInput input, Torappu.Battle.GameMode.GameModeFactory.RoguelikeGameMode gameMode) { throw new NoImpl(0x98cfe0); }
    [Rva(0x98d170)] public RoguelikeBattleTopicHolder() { throw new NoImpl(0x98d170); }
}
