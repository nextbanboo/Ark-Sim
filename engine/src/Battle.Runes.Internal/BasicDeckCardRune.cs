using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public abstract partial class BasicDeckCardRune : Rune
{
    public override Rune.RuneTarget targetMask { [Rva(0xd9d600)] get { throw new NoImpl(0xd9d600); } }
    [Rva(0xd9d2e0)] public sealed override void PreprocessCharacter(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xd9d2e0); }
    [Rva(0xd9d360)] public sealed override void PreprocessEnemy(Torappu.LevelData.EnemyData data, Torappu.Battle.Enemy enemy) { throw new NoImpl(0xd9d360); }
    [Rva(0xd9d4d0)] public sealed override void PreprocessTile(ref Torappu.TileData tileData, Torappu.GridPosition pos, Torappu.Battle.Tile tile) { throw new NoImpl(0xd9d4d0); }
    [Rva(0xd9d470)] public sealed override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xd9d470); }
    [Rva(0xd9d3e0)] public sealed override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xd9d3e0); }
    [Rva(0xd9d560)] public BasicDeckCardRune() { }
}
