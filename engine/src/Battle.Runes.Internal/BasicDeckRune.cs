using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public abstract partial class BasicDeckRune : Rune
{
    public override Rune.RuneTarget targetMask { [Rva(0xdb5150)] get { throw new NoImpl(0xdb5150); } }
    [Rva(0xdb4d60)] public sealed override void PreprocessCharacter(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xdb4d60); }
    [Rva(0xdb4e40)] public sealed override void PreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xdb4e40); }
    [Rva(0xdb4fb0)] public sealed override void PreprocessTile(ref Torappu.TileData tileData, Torappu.GridPosition pos, Torappu.Battle.Tile tile) { throw new NoImpl(0xdb4fb0); }
    [Rva(0xdb4de0)] public sealed override void PreprocessDeck(System.Collections.Generic.IList<Torappu.Battle.Deck.Card> cards) { throw new NoImpl(0xdb4de0); }
    [Rva(0xdb4f50)] public sealed override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xdb4f50); }
    [Rva(0xdb4ec0)] public sealed override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xdb4ec0); }
    [Rva(0xdb50f0)] public BasicDeckRune() { }
}
