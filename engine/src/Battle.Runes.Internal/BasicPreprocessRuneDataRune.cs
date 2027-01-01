using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public abstract partial class BasicPreprocessRuneDataRune : Rune
{
    public sealed override Rune.RuneTarget targetMask { [Rva(0xdb6170)] get { throw new NoImpl(0xdb6170); } }
    [Rva(0xdb5e30)] public sealed override void PreprocessCharacter(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xdb5e30); }
    [Rva(0xdb5f10)] public sealed override void PreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xdb5f10); }
    [Rva(0xdb6080)] public sealed override void PreprocessTile(ref Torappu.TileData tileData, Torappu.GridPosition pos, Torappu.Battle.Tile tile) { throw new NoImpl(0xdb6080); }
    [Rva(0xdb6020)] public sealed override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xdb6020); }
    [Rva(0xdb5f90)] public sealed override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xdb5f90); }
    [Rva(0xdb5eb0)] public sealed override void PreprocessDeck(System.Collections.Generic.IList<Torappu.Battle.Deck.Card> cards) { throw new NoImpl(0xdb5eb0); }
    [Rva(0xdb6110)] public BasicPreprocessRuneDataRune() { }
}
