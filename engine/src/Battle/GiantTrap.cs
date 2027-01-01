using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class GiantTrap : BossHudTrap
{
    public Vector2 _locateRangeOffset;
    public float _minBlockDistToTarget;
    public bool _rewriteTileOptionsOnAllLocateTiles;
    public DirectionColliderData m_defaultColliderDatas;
    public List<DirectionColliderData> m_directionColliderDatas;
    public List<Vector2> m_locatePositions;
    public List<Tile> m_locateTiles;

    public override float blockRadiusSquare
    {
        [Rva(0xb22d10)] get { return 0.49999037f; }
    }
    public override Torappu.Battle.TPhysic2D.TCircle blockCircle
    {
        [Rva(0xb22c60)] get { throw new NoImpl(0xb22c60); }
    }
    public override float minBlockDistToTarget
    {
        [Rva(0xb22e90)] get { return _minBlockDistToTarget; }
    }
    public List<Vector2> locatePositions
    {
        [Rva(0xb22dd0)] get { return m_locatePositions; }
    }
    public override Vector2 hudOffset
    {
        [Rva(0xb22d70)] get { throw new NoImpl(0xb22d70); }
    }
    public List<Tile> locateTiles
    {
        [Rva(0xb22e30)] get { return m_locateTiles; }
    }
    [Rva(0xb215f0)] public override void LocateOnTile(Tile tile, bool spawnManually, bool freelyFromDeck) { throw new NoImpl(0xb215f0); }
    [Rva(0xb221f0)] public override void OnSwitchMode(UnitMode next, UnitMode last, bool restartFSM) { throw new NoImpl(0xb221f0); }
    [Rva(0xb22a50)] public bool _CheckShouldAdjustColliderData() { throw new NoImpl(0xb22a50); }
    [Rva(0xb21ed0)] public override void OnFinish(FinishReason reason) { throw new NoImpl(0xb21ed0); }
    [Rva(0xb213e0)] public override bool CheckInBlockRange(Entity target, float shrink) { throw new NoImpl(0xb213e0); }
    [Rva(0xb22b00)] public GiantTrap() { throw new NoImpl(0xb22b00); }

    public partial class DirectionColliderData
    {
        public SharedConsts.Direction direction;
        public Vector2 offset;
        public Vector2 size;

        [Rva(0x52acc0)] public DirectionColliderData() { }
    }
}
