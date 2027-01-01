using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static partial class GameLevelEventUtils
{
    public static bool s_gameLevelEventDictInited;
    public static Dictionary<GameLevelEvent, string> s_gameLevelEventDict;
    public static Dictionary<string, GameLevelEvent> s_gameLevelEventInvertDict;
    public static uint s_gameLevelEventCustomEnumIndex;
    public static int s_gameLevelEventHashCode;

    public static Dictionary<GameLevelEvent, string> gameLevelEventDict
    {
        [Rva(0x5476d0)] get { _InitGameLevelEventDict(); return s_gameLevelEventDict; }
    }
    public static Dictionary<string, GameLevelEvent> gameLevelEventInvertDict
    {
        [Rva(0x547730)] get { _InitGameLevelEventDict(); return s_gameLevelEventInvertDict; }
    }
    [Rva(0x547460)] public static void _InitGameLevelEventDict()
    {
        if (s_gameLevelEventDictInited) return;
        s_gameLevelEventDictInited = true;
        s_gameLevelEventDict = new Dictionary<GameLevelEvent, string>();
        s_gameLevelEventInvertDict = new Dictionary<string, GameLevelEvent>();
        for (GameLevelEvent ev = 0; ev < GameLevelEvent.MAX; ++ev)
        {
            string name = ev.ToString();
            s_gameLevelEventDict.Add(ev, name);
            s_gameLevelEventInvertDict.Add(name, ev);
        }
    }
    [Rva(0x547260)] public static GameLevelEvent GetEnum(string customEventKey)
    {
        if (gameLevelEventInvertDict.TryGetValue(customEventKey, out GameLevelEvent result)) return result;
        result = (GameLevelEvent)s_gameLevelEventCustomEnumIndex;
        gameLevelEventDict.Add(result, customEventKey);
        gameLevelEventInvertDict.Add(customEventKey, result);
        --s_gameLevelEventCustomEnumIndex;
        return result;
    }
    static GameLevelEventUtils() { } // .cctor 0x547690: static data is imported from original memory
}
