using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class CharacterSharedTileAuraAbility : AuraAbility
{
    public bool _showEffectWhenAttach;
    public string _tileEffectKey;
    public float _effectInterval;
    public List<Tile> m_showEffectTile;
    public List<BoxCollider2D> m_cachedcolliders;
    public List<BoxCollider2D> m_extraColliders;
    public int m_curTile;
    public int m_cntTileRow;
    public int m_cntOriginalTiles;
    public Vector2 m_offset;
    public ObjectPtr<Character> m_character;
    public PeriodicTimer m_effectTimer;

    public override bool preserveDisabledCollidersOnRestart
    {
        [Rva(0xfd21d0)] get { return true; }
    }
    [Rva(0xfcfeb0)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0xfcfeb0); }
    [Rva(0xfcfe30)] public override void DoAttach(Entity owner) { throw new NoImpl(0xfcfe30); }
    [Rva(0xfd0490)] public override void OnDetached() { throw new NoImpl(0xfd0490); }
    [Rva(0xfd0950)] public void RefreshExtraArea() { throw new NoImpl(0xfd0950); }
    [Rva(0xfd0f50)] public void _RefreshExtraTileEffects(ChoseTileDatas tileData) { throw new NoImpl(0xfd0f50); }
    [Rva(0xfd03d0)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xfd03d0); }
    [Rva(0xfd06e0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0xfd06e0); }
    [Rva(0xfd1890)] public void _SetColliderOffset() { throw new NoImpl(0xfd1890); }
    [Rva(0xfd0e00)] public ChoseTileDatas _GetTileDatas() { throw new NoImpl(0xfd0e00); }
    [Rva(0xfd1ac0)] public int _SetTilesCollider() { throw new NoImpl(0xfd1ac0); }
    [Rva(0xfd2030)] public CharacterSharedTileAuraAbility() { throw new NoImpl(0xfd2030); }

    public partial class ChoseTileDatas
    {
        public List<Tile> tilesRow;
        public List<Tile> tilesCol;
        public List<KeyValuePair<Vector2, Vector2>> colliders;

        public List<Tile> extraTiles { get; set; }
        public Tile extraCenter { get; set; }
        public List<KeyValuePair<Vector2, Vector2>> extraColliders { get; set; }
        [Rva(0xfd2230)] public ChoseTileDatas() { throw new NoImpl(0xfd2230); }
    }
}
