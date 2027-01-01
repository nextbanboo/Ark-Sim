using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public abstract partial class BasicMapRune : Rune
{
    public System.Collections.Generic.List<Torappu.GridPosition> m_locationList;
    public sealed override Rune.RuneTarget targetMask { [Rva(0xdb5bb0)] get { throw new NoImpl(0xdb5bb0); } }
    [Rva(0xdb5560)] public override void OnInit() { throw new NoImpl(0xdb5560); }
    [Rva(0xdb5850)] public sealed override void PreprocessTile(ref Torappu.TileData tData, Torappu.GridPosition pos, Torappu.Battle.Tile tile) { throw new NoImpl(0xdb5850); }
    [Rva(0xdb5600)] public sealed override void PreprocessCharacter(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xdb5600); }
    [Rva(0xdb57f0)] public sealed override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xdb57f0); }
    [Rva(0xdb5760)] public sealed override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xdb5760); }
    [Rva(0xdb56e0)] public sealed override void PreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xdb56e0); }
    [Rva(0xdb5680)] public sealed override void PreprocessDeck(System.Collections.Generic.IList<Torappu.Battle.Deck.Card> cards) { throw new NoImpl(0xdb5680); }
    public abstract void DoPreprocessTile(ref Torappu.TileData tData, Torappu.GridPosition pos, Torappu.Battle.Tile tile);
    [Rva(0xdb5b50)] public BasicMapRune() { }
}
