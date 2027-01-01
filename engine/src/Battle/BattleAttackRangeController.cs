using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleAttackRangeController
{
    public Dictionary<Character, List<Tile>> m_attackRangeTiles;
    public Dictionary<Character, List<Tile>> m_originAttackRangeTiles;
    public List<IRangeListener> m_rangeListeners;
    public List<KeyValuePair<IRangeListener, Character>> m_rangeListenersWithOwner;

    public Dictionary<Character, List<Tile>> attackRangeTiles
    {
        [Rva(0x94a870)] get { return m_attackRangeTiles; }
    }
    public Dictionary<Character, List<Tile>> originAttackRangeTiles
    {
        [Rva(0x94a8d0)] get { return m_originAttackRangeTiles; }
    }
    [Rva(0x9492a0)] public void BindOwner(IRangeListener listener, Character character) { m_rangeListenersWithOwner.Add(new KeyValuePair<IRangeListener, Character>(listener, character)); }
    [Rva(0x9491e0)] public void AddRangeListener(IRangeListener listener) { if (listener != null && !m_rangeListeners.Contains(listener)) m_rangeListeners.Add(listener); }
    [Rva(0x949420)] public void RemoveRangeListener(IRangeListener listener) { if (listener != null) m_rangeListeners.Remove(listener); }
    [Rva(0x9494c0)] public void RemoveRangeListener(Character character)
    {
        for (int i = m_rangeListenersWithOwner.Count - 1; i >= 0; i--)
            if (m_rangeListenersWithOwner[i].Value == character)
            {
                m_rangeListeners.Remove(m_rangeListenersWithOwner[i].Key);
                m_rangeListenersWithOwner.RemoveAt(i);
            }
    }
    [Rva(0x94a4c0)] public BattleAttackRangeController()
    {
        m_attackRangeTiles = new Dictionary<Character, List<Tile>>();
        m_originAttackRangeTiles = new Dictionary<Character, List<Tile>>();
        m_rangeListeners = new List<IRangeListener>();
        m_rangeListenersWithOwner = new List<KeyValuePair<IRangeListener, Character>>();
        BattleController.instance.eventPool.On((BattleEvent)5, _OnUnitBorn);
        BattleController.instance.eventPool.On((BattleEvent)6, _OnUnitFinish);
        BattleController.instance.eventPool.On((BattleEvent)0x1c, _OnUnitReborn);
        BattleController.instance.eventPool.On((BattleEvent)0x2a, _OnUnitAttackRangeUpdated);
        _Init();
    }
    [Rva(0x949820)] public void _Init()
    {
        var manager = BattleController.instance.unitManager;
        if (manager == null) return;
        m_attackRangeTiles.Clear();
        m_originAttackRangeTiles.Clear();
        var units = manager.characters;
        for (int i = 0; i < units.count; i++)
        {
            var character = units[i] as Character;
            if (character != null && character.isValid && character.alive) _RefreshCharacterRangeTiles(character);
        }
    }
    [Rva(0x949e10)] public void _OnUnitBorn(object arg)
    {
        var character = arg as Character;
        if (!_ValidCharacter(character)) return;
        _RefreshCharacterRangeTiles(character);
        _OnCharacterAttackRangeUpdate(character);
    }
    [Rva(0x94a200)] public void _OnUnitReborn(object arg)
    {
        var character = arg as Character;
        if (!_ValidCharacter(character)) return;
        _RefreshCharacterRangeTiles(character);
        _OnCharacterAttackRangeUpdate(character);
    }
    [Rva(0x949f20)] public void _OnUnitFinish(object arg)
    {
        var character = arg as Character;
        if (character == null) return;
        if (m_attackRangeTiles.Remove(character) | m_originAttackRangeTiles.Remove(character)) _OnCharacterAttackRangeUpdate(character);
        RemoveRangeListener(character);
    }
    [Rva(0x949d00)] public void _OnUnitAttackRangeUpdated(object arg)
    {
        var character = arg as Character;
        if (_ValidCharacter(character) && _RefreshCharacterRangeTiles(character)) _OnCharacterAttackRangeUpdate(character);
    }
    [Rva(0x94a3f0)] public bool _ValidCharacter(Character character) { return character != null && character.inited && !character.isDummy; }
    [Rva(0x94a310)] public bool _RefreshCharacterRangeTiles(Character character)
    {
        return _CheckAndUpdateTiles(m_attackRangeTiles, character.attackRangeTiles, character) | _CheckAndUpdateTiles(m_originAttackRangeTiles, character.originAttackRangeTiles, character);
    }
    [Rva(0x949660)] public bool _CheckAndUpdateTiles(Dictionary<Character, List<Tile>> tilesDict, List<Tile> charTiles, Character character)
    {
        if (!tilesDict.TryGetValue(character, out var tiles)) { tilesDict.Add(character, new List<Tile>(charTiles)); return true; }
        if (ArrayUtil.Same(charTiles, tiles)) return false;
        tiles.Clear();
        tiles.AddRange(charTiles);
        return true;
    }
    [Rva(0x949a40)] public void _OnCharacterAttackRangeUpdate(Character character)
    {
        foreach (var listener in m_rangeListeners) listener.OnCharacterAttackRangeUpdate(character, m_attackRangeTiles);
    }

    public partial interface IRangeListener
    {
        void OnCharacterAttackRangeUpdate(Character character, Dictionary<Character, List<Tile>> allRangeTiles);
    }
}
