using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharacterDB : Torappu.DB.SimpleKVTable<CharacterData, CharacterDB>
{
    public List<string> m_allCharacterIds;

    public List<string> allCharacterIds
    {
        [Rva(0x2056dd0)] get { throw new NoImpl(0x2056dd0); }
    }
    [Rva(0x20567e0)] public bool ContainsKey(string key) { throw new NoImpl(0x20567e0); }
    [Rva(0x2056710)] public bool CharUtilOnlyTryGetValue(string charId, out CharacterData result) { throw new NoImpl(0x2056710); }
    [Rva(0x2056a80)] public override void OnInit() { throw new NoImpl(0x2056a80); }
    [Rva(0x2056890)] public bool EditorTryGetValue(string charId, out CharacterData result) { throw new NoImpl(0x2056890); }
    [Rva(0x2056c30)] public bool TryGetValue(string charId, out CharacterData result) { throw new NoImpl(0x2056c30); }
    [Rva(0x2056960)] public CharacterData GetValueOrDefault(string charId) { throw new NoImpl(0x2056960); }
    [Rva(0x2056a10)] public IList<CharacterData> GetValues(IList<string> keys) { throw new NoImpl(0x2056a10); }
    [Rva(0x2056d00)] public CharacterDB() { throw new NoImpl(0x2056d00); }
}
