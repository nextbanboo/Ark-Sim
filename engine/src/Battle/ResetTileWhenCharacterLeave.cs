using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ResetTileWhenCharacterLeave : Tile.Behaviour
{
    public string[] _excludeKeys;
    public bool _resetTileOptions;
    public bool _resetTileMode;
    public List<Character> m_excludeCharacters;

    [Rva(0x90ecb0)] public override void Init(Tile tile) { base.Init(tile); m_excludeCharacters.Clear(); }
    [Rva(0x90ed60)] public override void OnEntityLeave(Entity entity)
    {
        var character = entity as Character;
        if (character == null || CollectionExtensions.ContainsItem(_excludeKeys, character.id) || !_CheckLeaveEntityTheLastOnTile())
            return;
        if (m_excludeCharacters.Contains(character))
            m_excludeCharacters.Remove(character);
        else
            _ResetTile();
    }
    [Rva(0x90ebc0)] public void AddExcludeCharacter(Character character) { if (character != null && !m_excludeCharacters.Contains(character)) m_excludeCharacters.Add(character); }
    [Rva(0x90efd0)] public void RemoveExcludeCharacter(Character character) { if (character != null && m_excludeCharacters.Contains(character)) m_excludeCharacters.Remove(character); }
    [Rva(0x90f1a0)] public void _ResetTile() { if (_resetTileOptions) tile.RestoreOptions(); if (_resetTileMode) { var t = tile as DynamicBuffTile; if (t != null) t.ResetMode(); } }
    [Rva(0x90f0d0)] public bool _CheckLeaveEntityTheLastOnTile() { return tile.tileBuildSlotsCount < 2; }
    [Rva(0x90f4a0)] public ResetTileWhenCharacterLeave() { throw new NoImpl(0x90f4a0); }
}
