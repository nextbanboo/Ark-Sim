using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class MapEffect : Effect, ITileListener
{
    public Vector3 _spawnMapOffset;
    public bool _pauseIfTileIsLocated;
    public bool _forceZeroHeight;
    public float _delayToFinish;
    public Tile m_tile;

    public override float delayToRecycle
    {
        [Rva(0x12c87d0)] get { return _delayToFinish; }
    }
    public Tile tile
    {
        [Rva(0x12c8a10)] get { return m_tile; }
    }
    public override bool allowAutoReuse
    {
        [Rva(0x12c8770)] get { return default; }
    }
    public override int preloadCnt
    {
        [Rva(0x12c8950)] get { return 10; }
    }
    public override SpawnLocation spawnLocation
    {
        [Rva(0x12c89b0)] get { return default; }
    }
    public override bool useBodyDirection
    {
        [Rva(0x12c8a70)] get { return default; }
    }
    public override bool holdByOwner
    {
        [Rva(0x12c8890)] get { return default; }
    }
    public override bool overwriteHeight
    {
        [Rva(0x12c88f0)] get { return default; }
    }
    public override float heightOffset
    {
        [Rva(0x12c8830)] get { return default; }
    }
    [Rva(0x12c8440)] [Visual] public void Play(MapEffectData data) { }
    [Rva(0x12c8030)] [Visual] public override void OnBeforePlay() { base.OnBeforePlay(); }
    [Rva(0x12c81f0)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12c8390)] [Visual] public override void OnPausedUpdated(bool originIsPaused) { base.OnPausedUpdated(originIsPaused); }
    [Rva(0x12c85c0)] [Visual] public void SetTile(Tile tile) { }
    [Rva(0x12c82e0)] [Visual] public void OnLocatedCharacterUpdate(Character character) { }
    [Rva(0x12c8130)] [Visual] public void OnEntityEnter(Entity entity) { }
    [Rva(0x12c8190)] [Visual] public void OnEntityLeave(Entity entity) { }
    [Rva(0x12c86d0)] [Visual] public MapEffect() { }
}
