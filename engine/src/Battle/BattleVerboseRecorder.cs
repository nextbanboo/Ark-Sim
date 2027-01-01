using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleVerboseRecorder : IBattleModule
{
    public const string SAVE_DIR = "BattleLog";
    public const string FILENAME_FORMAT = "{0}/BattleLog_{1}/B-{2}.log";
    public const string MULTIPLAYER_SIDE_A_FILENAME_FORMAT = "{0}/MultiBattleLog_Player_A{1}/B-{2}.log";
    public const string MULTIPLAYER_SIDE_B_FILENAME_FORMAT = "{0}/MultiBattleLog_Player_B{1}/B-{2}.log";
    public static Func<BattleVerboseRecorder> createOverride;
    public List<LogItem> m_detailLogs;
    public DebugPrinter m_debugPrinter;
    public FileLogger m_logger;

    public static bool isMultiLayerRecord
    {
        [Rva(0x75b0e0)] get { throw new NoImpl(0x75b0e0); }
    }
    [Rva(0x758800)] public static string GetLogDirPath() { throw new NoImpl(0x758800); }
    [Rva(0x759260)] public void _OnAppliedModifier(object arg) { throw new NoImpl(0x759260); }
    [Rva(0x75a530)] public void _OnSkillCast(object arg) { throw new NoImpl(0x75a530); }
    [Rva(0x75a840)] public void _OnUnitBorn(object arg) { throw new NoImpl(0x75a840); }
    [Rva(0x75a300)] public void _OnRallyPointReborn(object arg) { throw new NoImpl(0x75a300); }
    [Rva(0x75ab70)] public void _OnUnitFinish(object arg) { throw new NoImpl(0x75ab70); }
    [Rva(0x759f50)] public void _OnBuffStart(object arg) { throw new NoImpl(0x759f50); }
    [Rva(0x759d00)] public void _OnBuffFinish(object arg) { throw new NoImpl(0x759d00); }
    [Rva(0x75a790)] public void _OnSnapShot(object arg) { throw new NoImpl(0x75a790); }
    [Rva(0x75a250)] public void _OnPlayerOperation(object arg) { throw new NoImpl(0x75a250); }
    [Rva(0x75a1a0)] public void _OnGiveUpGame(object arg) { throw new NoImpl(0x75a1a0); }
    [Rva(0x527f60)] public void OnGameReady() { }
    [Rva(0x7589b0)] public virtual void OnGameReset(BattleController controller) { throw new NoImpl(0x7589b0); }
    [Rva(0x758840)] public void OnGameInit(LevelData.Options levelOptions) { throw new NoImpl(0x758840); }
    [Rva(0x758cb0)] public void OnGameStart() { throw new NoImpl(0x758cb0); }
    [Rva(0x7588a0)] public void OnGameOver(BattleController.GameResult result) { throw new NoImpl(0x7588a0); }
    [Rva(0x758790)] public void ClearAll() { throw new NoImpl(0x758790); }
    [Rva(0x759000)] public virtual void _AppendLog(LogItem log) { throw new NoImpl(0x759000); }
    [Rva(0x758d40)] public SourceOrTargetRef _AnalyzeComplexSource(ref Modifier modifier, ref Context.Snapshot snapshot) { throw new NoImpl(0x758d40); }
    [Rva(0x75ae30)] public virtual void _ResetLogger() { throw new NoImpl(0x75ae30); }
    [Rva(0x75ade0)] public void _ReleaseLogger() { throw new NoImpl(0x75ade0); }
    [Rva(0x759230)] public string _GetFileFormat() { throw new NoImpl(0x759230); }
    [Rva(0x75afc0)] public BattleVerboseRecorder() { throw new NoImpl(0x75afc0); }

    public partial struct SourceOrTargetRef
    {
        public static SourceOrTargetRef NULL;
        public const int MAX_MAP_COLUMNS = 100;
        public Type type;
        public string key;
        public uint uniqueId;
        public PlayerSide playerSide;
        public MapLayer mapLayer;

        public bool isNull
        {
            [Rva(0x7660a0)] get { return type == 0; }
        }
        [Rva(0x765c70)] public static SourceOrTargetRef Of(Entity entity) { throw new NoImpl(0x765c70); }
        [Rva(0x765f50)] public static SourceOrTargetRef Of(Tile tile) { throw new NoImpl(0x765f50); }
        [Rva(0x765ff0)] public static SourceOrTargetRef Of(Buff buff) { throw new NoImpl(0x765ff0); }
        [Rva(0x766090)] public static uint _MergeGridPos(GridPosition gridPos) { throw new NoImpl(0x766090); }
        [Rva(0x766040)] public static GridPosition SplitGridPos(uint value) { throw new NoImpl(0x766040); }
        static SourceOrTargetRef() { } // .cctor 0x527f60: static data is imported from original memory

        public enum Type : byte
        {
            NONE = 0,
            CHARACTER = 1,
            ENEMY = 2,
            TILE = 3,
            BUFF = 4,
        }
    }

    public partial struct LogItem
    {
        public Type type;
        public uint frameCnt;
        public SourceOrTargetRef source;
        public SourceOrTargetRef target;
        public ModifierDelta modifier;
        public object extraData;
        public object extraData2;


        public enum Type : byte
        {
            BATTLE_START = 0,
            BATTLE_FINISH = 1,
            UNIT_BORN = 2,
            UNIT_FINISH = 3,
            BUFF_START = 4,
            BUFF_FINISH = 5,
            SKILL_CAST = 6,
            MODIFY_HP = 7,
            MODIFY_SP = 8,
            MODIFY_COST = 9,
            MODIFY_LIFE_POINT = 10,
            MODIFY_LIFE_POINT_A = 11,
            MODIFY_LIFE_POINT_B = 12,
            MODIFY_CHAR_LIMIT = 13,
            RALLYPOINT_REBORN = 14,
            SNAP_SHOT = 15,
            PLAYER_OPERATION = 16,
            MODIFY_COST_SIDE_A = 17,
            MODIFY_COST_SIDE_B = 18,
            MODIFY_EP = 19,
            MODIFY_CHAR_LIMIT_A = 20,
            MODIFY_CHAR_LIMIT_B = 21,
        }

        public partial struct ModifierDelta
        {
            public float realDelta;
            public float afterValue;

        }
    }

    public partial interface IPrinter
    {
        string PrintLog(ref LogItem log);
    }

    public partial class DebugPrinter : IPrinter
    {
        public System.Text.StringBuilder m_builder;

        [Rva(0x75c060)] public string PrintLog(ref LogItem log) { throw new NoImpl(0x75c060); }
        [Rva(0x75cab0)] public void _PrintRef(ref SourceOrTargetRef refItem) { throw new NoImpl(0x75cab0); }
        [Rva(0x75c8f0)] public void _PrintExtraData(object extraData) { throw new NoImpl(0x75c8f0); }
        [Rva(0x75c950)] public void _PrintModifierDelta(ref LogItem.ModifierDelta delta, bool showAbsDelta) { throw new NoImpl(0x75c950); }
        [Rva(0x75c750)] public void _PrintCommonModifier(ref LogItem log, string token) { throw new NoImpl(0x75c750); }
        [Rva(0x75cd10)] public DebugPrinter() { throw new NoImpl(0x75cd10); }
    }
}
