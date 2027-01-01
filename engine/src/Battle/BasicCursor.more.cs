using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class BasicCursor
{
    public partial class PatrolMoveCheckpoint : MoveCheckpoint
    {
        public const int LOOP_MAX = 50;
        public int m_loopCursor;
        public bool m_inDeadLoop;

        [Rva(0x8edba0)] public PatrolMoveCheckpoint(RouteData.CheckpointData data, Route.Node[,] nextMap, int checkpointIndex, BasicCursor cursor) : base(data, nextMap, checkpointIndex, cursor) { }
        [Rva(0x8fd340)] public bool IsValidPatrolCheckPoint(Checkpoint cp) { throw new NoImpl(0x8fd340); }
        [Rva(0x8fd680)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x8fd680); }
        [Rva(0x8fd370)] public override int NextCursor(int cur_cursor) { throw new NoImpl(0x8fd370); }
        [Rva(0x8fd260)] public override Vector2 GetNextDirection(Vector2 pos) { throw new NoImpl(0x8fd260); }
        [Rva(0x8fd2c0)] public override GridPosition GetNextGrid(GridPosition grid) { throw new NoImpl(0x8fd2c0); }
        [Rva(0x8fd240)] public override bool CheckReached(Vector2 pos) { throw new NoImpl(0x8fd240); }
        protected PatrolMoveCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class DisappearCheckpoint : Checkpoint
    {
        [Rva(0x52eff0)] public DisappearCheckpoint(RouteData.CheckpointData data, BasicCursor cursor) : base(data, cursor) { }
        [Rva(0x5477a0)] public override bool CheckReached(GridPosition grid) { return true; }
        [Rva(0x5477a0)] public override bool CheckReached(Vector2 pos) { return true; }
        [Rva(0x5223b0)] public override Vector2 GetNextDirection(Vector2 pos) { return Vector2.zero; }
        [Rva(0x8e5c00)] public override GridPosition GetNextGrid(GridPosition grid) { throw new NoImpl(0x8e5c00); }
        [Rva(0x8ebe90)] public override void OnBegin() { cursor.m_obj.SetDisappeared(true); }
        protected DisappearCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class AppearAtPosCheckpoint : PosRelatedCheckpoint
    {
        public override GridPosition targetGrid
        {
            [Rva(0x8e5e30)] get { return data.position; }
        }
        public override Vector2 targetPos
        {
            [Rva(0x8e5e50)] get { return data.position.asLocalPosition+data.reachOffset; }
        }
        public override bool needUpdateLocationAfterReached
        {
            [Rva(0x5477a0)] get { return true; }
        }
        [Rva(0x52eff0)] public AppearAtPosCheckpoint(RouteData.CheckpointData data, BasicCursor cursor) : base(data, cursor) { }
        [Rva(0x5477a0)] public override bool CheckReached(GridPosition grid) { return true; }
        [Rva(0x5477a0)] public override bool CheckReached(Vector2 pos) { return true; }
        [Rva(0x5223b0)] public override Vector2 GetNextDirection(Vector2 pos) { return Vector2.zero; }
        [Rva(0x8e5c00)] public override GridPosition GetNextGrid(GridPosition grid) { throw new NoImpl(0x8e5c00); }
        [Rva(0x8e5db0)] public override void OnBegin() { cursor.m_obj.SetPosition(targetPos);cursor.m_obj.SetDisappeared(false); }
        protected AppearAtPosCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class WaitForPlayTimeCheckpoint : Checkpoint
    {
        public bool isReached
        {
            [Rva(0x8ff760)] get { throw new NoImpl(0x8ff760); }
        }
        [Rva(0x52eff0)] public WaitForPlayTimeCheckpoint(RouteData.CheckpointData data, BasicCursor cursor) : base(data, cursor) { }
        [Rva(0x5223b0)] public override Vector2 GetNextDirection(Vector2 pos) { return Vector2.zero; }
        [Rva(0x8e5c00)] public override GridPosition GetNextGrid(GridPosition grid) { throw new NoImpl(0x8e5c00); }
        [Rva(0x8ff750)] public override bool CheckReached(Vector2 pos) { throw new NoImpl(0x8ff750); }
        [Rva(0x8ff750)] public override bool CheckReached(GridPosition grid) { throw new NoImpl(0x8ff750); }
        protected WaitForPlayTimeCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class WaitCurrentWaveTimeCheckpoint : Checkpoint
    {
        public bool isReached
        {
            [Rva(0x8ff620)] get { throw new NoImpl(0x8ff620); }
        }
        [Rva(0x52eff0)] public WaitCurrentWaveTimeCheckpoint(RouteData.CheckpointData data, BasicCursor cursor) : base(data, cursor) { }
        [Rva(0x5223b0)] public override Vector2 GetNextDirection(Vector2 pos) { return Vector2.zero; }
        [Rva(0x8e5c00)] public override GridPosition GetNextGrid(GridPosition grid) { throw new NoImpl(0x8e5c00); }
        [Rva(0x8ff610)] public override bool CheckReached(Vector2 pos) { throw new NoImpl(0x8ff610); }
        [Rva(0x8ff610)] public override bool CheckReached(GridPosition grid) { throw new NoImpl(0x8ff610); }
        protected WaitCurrentWaveTimeCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class WaitCurrentFragmentTimeCheckpoint : Checkpoint
    {
        public bool isReached
        {
            [Rva(0x8ff4e0)] get { return cursor.snapshot.fragmentStartTime + (FP)data.time <= BattleController.userFixedPlayTime; }
        }
        [Rva(0x52eff0)] public WaitCurrentFragmentTimeCheckpoint(RouteData.CheckpointData data, BasicCursor cursor) : base(data, cursor) { }
        [Rva(0x5223b0)] public override Vector2 GetNextDirection(Vector2 pos) { return Vector2.zero; }
        [Rva(0x8e5c00)] public override GridPosition GetNextGrid(GridPosition grid) { throw new NoImpl(0x8e5c00); }
        [Rva(0x8ff4d0)] public override bool CheckReached(Vector2 pos) { return isReached; }
        [Rva(0x8ff4d0)] public override bool CheckReached(GridPosition grid) { return isReached; }
        protected WaitCurrentFragmentTimeCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class AlertCheckpoint : Checkpoint
    {
        [Rva(0x52eff0)] public AlertCheckpoint(RouteData.CheckpointData data, BasicCursor cursor) : base(data, cursor) { }
        [Rva(0x5223b0)] public override Vector2 GetNextDirection(Vector2 pos) { return Vector2.zero; }
        [Rva(0x8e5c00)] public override GridPosition GetNextGrid(GridPosition grid) { throw new NoImpl(0x8e5c00); }
        [Rva(0x5477a0)] public override bool CheckReached(Vector2 pos) { return true; }
        [Rva(0x5477a0)] public override bool CheckReached(GridPosition grid) { return true; }
        [Rva(0x8e5c10)] public override void OnBegin() { throw new NoImpl(0x8e5c10); }
        protected AlertCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class WaitBossrushWaveCheckPoint : Checkpoint
    {
        public int m_bossrushWave;
        public Torappu.Battle.GameMode.GameModeFactory.BossRushGameMode m_bossRushGameMode;

        public bool isReached
        {
            [Rva(0x8ff0a0)] get { throw new NoImpl(0x8ff0a0); }
        }
        [Rva(0x8ff350)] public WaitBossrushWaveCheckPoint(RouteData.CheckpointData data, BasicCursor cursor) : base(data, cursor) { m_bossRushGameMode = BattleController.instance.gameMode as GameMode.GameModeFactory.BossRushGameMode; }
        [Rva(0x8ff0a0)] public override bool CheckReached(GridPosition grid) { throw new NoImpl(0x8ff0a0); }
        [Rva(0x8ff0a0)] public override bool CheckReached(Vector2 pos) { throw new NoImpl(0x8ff0a0); }
        [Rva(0x5223b0)] public override Vector2 GetNextDirection(Vector2 pos) { return Vector2.zero; }
        [Rva(0x8e5c00)] public override GridPosition GetNextGrid(GridPosition grid) { throw new NoImpl(0x8e5c00); }
        [Rva(0x8ff0e0)] public override void OnBegin() { throw new NoImpl(0x8ff0e0); }
        protected WaitBossrushWaveCheckPoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class MapOffsetMoveCheckpoint : PatrolMoveCheckpoint
    {
        public override Vector2 targetPos
        {
            [Rva(0x8edc20)] get { throw new NoImpl(0x8edc20); }
        }
        [Rva(0x8edba0)] public MapOffsetMoveCheckpoint(RouteData.CheckpointData data, Route.Node[,] nextMap, int checkpointIndex, BasicCursor cursor) : base(data, nextMap, checkpointIndex, cursor) { }
        [Rva(0x8edad0)] public override void OnBegin() { throw new NoImpl(0x8edad0); }
        [Rva(0x8ed880)] public override Vector2 GetNextDirection(Vector2 pos) { throw new NoImpl(0x8ed880); }
        protected MapOffsetMoveCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }
}
