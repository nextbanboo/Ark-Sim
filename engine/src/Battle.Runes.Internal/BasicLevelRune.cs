using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public abstract partial class BasicLevelRune : Rune
{
    [Rva(0xd9ddc0)] public sealed override void PreprocessCharacter(ref CharacterInOut inOut, Character character) { }
    [Rva(0xd9dea0)] public sealed override void PreprocessEnemy(LevelData.EnemyData data, Enemy enemy) { }
    [Rva(0xd9df20)] public sealed override void PreprocessTile(ref TileData tileData, GridPosition pos, Tile tile) { }
    [Rva(0xd9de40)] public sealed override void PreprocessDeck(IList<Deck.Card> cards) { }
    [Rva(0xd9dfb0)] public BasicLevelRune() { }
}
