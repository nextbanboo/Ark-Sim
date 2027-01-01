using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerData : Singleton<PlayerData>
{
    public const int FAKE_CHAR_INST_ID_ROOT = 8388608;
    public const int FAKE_CHAR_INST_ID_OFFSET = 65536;
    public string m_logToken;
    public string m_accessToken;
    public PlayerDataModel m_data;
    public Newtonsoft.Json.Linq.JObject m_rawData;
    public Dictionary<string, PlayerCharacter> m_charIdInstMap;
    public HashSet<string> m_existActSet;
    public HashSet<string> m_existSandboxPermSet;
    public ILuaPlayerData m_luaPlayerData;

    public Newtonsoft.Json.JsonSerializerSettings serializeSetting
    {
        [Rva(0x22599c0)] get { throw new NoImpl(0x22599c0); }
    }
    public string logToken
    {
        [Rva(0x2259960)] get { throw new NoImpl(0x2259960); }
    }
    public string accessToken
    {
        [Rva(0x22597e0)] get { throw new NoImpl(0x22597e0); }
    }
    public string chatMask
    {
        [Rva(0x2259840)] get { throw new NoImpl(0x2259840); }
    }
    public PlayerDataModel data
    {
        [Rva(0x22598b0)] get { throw new NoImpl(0x22598b0); }
    }
    [Rva(0x2259690)] public PlayerData() { throw new NoImpl(0x2259690); }
    [Rva(0x2258750)] public void Init(PlayerDataModel playerModel, Newtonsoft.Json.Linq.JObject rawData) { throw new NoImpl(0x2258750); }
    [Rva(0x2258990)] public void NotifyDataChanged(PlayerDataModel newDataModel, PlayerDataDelta delta) { throw new NoImpl(0x2258990); }
    [Rva(0x22588a0)] public static void LuaOnlyBindListener(ILuaPlayerData luaPlayerData) { throw new NoImpl(0x22588a0); }
    [Rva(0x22593d0)] public void _SyncDataToLua() { throw new NoImpl(0x22593d0); }
    [Rva(0x2258930)] public Newtonsoft.Json.Linq.JObject NetworkerOnlyRawData() { throw new NoImpl(0x2258930); }
    [Rva(0x22584b0)] public bool CheckIfActivityExists(string actId) { throw new NoImpl(0x22584b0); }
    [Rva(0x2258560)] public bool CheckIfSandboxExists(string topicId) { throw new NoImpl(0x2258560); }
    [Rva(0x2258690)] public PlayerCharacter GetCharInstById(string charId) { throw new NoImpl(0x2258690); }
    [Rva(0x2258610)] public static int GenerateFakeValidCharInstId(int bias, FakeInstType instType) { throw new NoImpl(0x2258610); }
    [Rva(0x2258830)] public static bool IsValidPlayerChar(int charInstId) { throw new NoImpl(0x2258830); }
    [Rva(0x2258a70)] public virtual void OnPlayerDataChanged(PlayerDataModel prevData, PlayerDataDelta delta) { throw new NoImpl(0x2258a70); }
    [Rva(0x2258ba0)] public void _OnDataChangeOnly_UpdateCharInstMap() { throw new NoImpl(0x2258ba0); }
    [Rva(0x2258da0)] public void _OnDataChangeOnly_UpdateExistActMap() { throw new NoImpl(0x2258da0); }
    [Rva(0x2259050)] public void _OnDataChangeOnly_UpdateExistSandboxPermSet() { throw new NoImpl(0x2259050); }

    public enum FakeInstType
    {
        VAULT = 0,
        ASSIST = 1,
        PREDEFINED = 2,
    }
}
