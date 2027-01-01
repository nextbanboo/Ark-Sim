using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattlePluginExternalHost : IBattleModule
{
    public BattleTutorialCommandPostChecker m_checker;

    [Rva(0x753980)] public void OnGameInit(LevelData.Options levelOptions) { throw new NoImpl(0x753980); }
    [Rva(0x753b30)] public void OnGameOver(BattleController.GameResult result) { m_checker = null; /* the original first unregisters it from the story controller; the simulation has no story */ }
    [Rva(0x753c40)] public void OnGameReset(BattleController controller) { }
    [Rva(0x753be0)] public void OnGameReady() { }
    [Rva(0x753ca0)] public void OnGameStart() { }
    [Rva(0x753d00)] public BattlePluginExternalHost() { }

    public partial class BattleTutorialCommandPostChecker : Torappu.AVG.ICommandPostChecker
    {
        public const string END_BATTLE_TARGET = "endBattleTarget";
        public Dictionary<string, Action<Torappu.AVG.Command>> m_postSignalCheckers;
        public ITileBuildableChecker m_tileBuildableCheckerForPutDown;
        public const float DEFAULT_DELAY = 3f;

        public Torappu.AVG.AVGTutorialPanel panel { get; set; }
        public string cmdName
        {
            [Rva(0x7584d0)] get { return "tutorial"; }
        }
        [Rva(0x756dc0)] public Dictionary<string, Action<Torappu.AVG.Command>> GenPostCheckers() { throw new NoImpl(0x756dc0); }
        [Rva(0x757660)] public void _PostCharacterInfo(Torappu.AVG.Command command) { throw new NoImpl(0x757660); }
        [Rva(0x7580b0)] public void _PostPutDown(Torappu.AVG.Command command) { throw new NoImpl(0x7580b0); }
        [Rva(0x757e60)] public void _PostPutDownPosCheck(Torappu.AVG.Command command) { throw new NoImpl(0x757e60); }
        [Rva(0x757c30)] public void _PostPutDownCharIdCheck(Torappu.AVG.Command command) { throw new NoImpl(0x757c30); }
        [Rva(0x756c30)] public void AppendTileBuildableChecker(ITileBuildableChecker buildableChecker) { throw new NoImpl(0x756c30); }
        [Rva(0x757480)] public void RemoveTileBuildableChecker() { throw new NoImpl(0x757480); }
        [Rva(0x7581c0)] public void _PostUseSkill(Torappu.AVG.Command command) { throw new NoImpl(0x7581c0); }
        [Rva(0x757960)] public void _PostExitCharacterMenu(Torappu.AVG.Command command) { throw new NoImpl(0x757960); }
        [Rva(0x757140)] public void OnPostCheckDelayFallback() { throw new NoImpl(0x757140); }
        [Rva(0x757340)] public void PostCheck(bool isTutorial, Torappu.AVG.Command command) { throw new NoImpl(0x757340); }
        [Rva(0x7570b0)] public void OnCommandFinished(bool isTutorial, Torappu.AVG.Command command) { throw new NoImpl(0x7570b0); }
        [Rva(0x7572c0)] public void OnStorySkipped(bool isTutorial) { throw new NoImpl(0x7572c0); }
        [Rva(0x758470)] public BattleTutorialCommandPostChecker() { }
    }
}
