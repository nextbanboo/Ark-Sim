using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public abstract partial class BasicCharacterRune : Rune
{
    public sealed override RuneTarget targetMask { [Rva(0xd9d280)] get { throw new NoImpl(0xd9d280); } }
    [Rva(0xd9ced0)] public override void PreprocessCharacter(ref CharacterInOut inOut, Character character) { throw new NoImpl(0xd9ced0); }
    [Rva(0xd9d0f0)] public sealed override void PreprocessLevelOptions(LevelData.Options options) { throw new NoImpl(0xd9d0f0); }
    [Rva(0xd9d060)] public sealed override void PreprocessLevelData(LevelData levelData, MapData mapData, ref RuneLevelExtraOutput extraData) { throw new NoImpl(0xd9d060); }
    [Rva(0xd9cfe0)] public sealed override void PreprocessEnemy(LevelData.EnemyData data, Enemy enemy) { throw new NoImpl(0xd9cfe0); }
    [Rva(0xd9d150)] public sealed override void PreprocessTile(ref TileData tileData, GridPosition pos, Tile tile) { throw new NoImpl(0xd9d150); }
    [Rva(0xd9cf80)] public sealed override void PreprocessDeck(IList<Deck.Card> cards) { throw new NoImpl(0xd9cf80); }
    public abstract void DoPreprocessChar(ref CharacterInOut inOut, Character character);
    [Rva(0xd9d1e0)] public BasicCharacterRune() { }
}
