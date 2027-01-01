using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public abstract partial class BasicEnemyRune : Rune
{
    public sealed override RuneTarget targetMask { [Rva(0xd9da10)] get { throw new NoImpl(0xd9da10); } }
    [Rva(0xd9d740)] public sealed override void PreprocessEnemy(LevelData.EnemyData data, Enemy enemy) { throw new NoImpl(0xd9d740); }
    [Rva(0xd9d660)] public sealed override void PreprocessCharacter(ref CharacterInOut inOut, Character character) { throw new NoImpl(0xd9d660); }
    [Rva(0xd9d880)] public sealed override void PreprocessLevelOptions(LevelData.Options options) { throw new NoImpl(0xd9d880); }
    [Rva(0xd9d7f0)] public sealed override void PreprocessLevelData(LevelData levelData, MapData mapData, ref RuneLevelExtraOutput extraData) { throw new NoImpl(0xd9d7f0); }
    [Rva(0xd9d8e0)] public sealed override void PreprocessTile(ref TileData tileData, GridPosition pos, Tile tile) { throw new NoImpl(0xd9d8e0); }
    [Rva(0xd9d6e0)] public sealed override void PreprocessDeck(IList<Deck.Card> cards) { throw new NoImpl(0xd9d6e0); }
    public abstract void DoPreprocessEnemy(LevelData.EnemyData data, Enemy enemy);
    [Rva(0xd9d970)] public BasicEnemyRune() { }
}
