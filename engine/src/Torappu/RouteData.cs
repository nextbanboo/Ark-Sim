using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RouteData
{
    public MotionMode motionMode;
    public GridPosition startPosition;
    public GridPosition endPosition;
    public Vector2 spawnRandomRange;
    public Vector2 spawnOffset;
    public CheckpointData[] checkpoints;
    public bool allowDiagonalMove;
    public bool visitEveryTileCenter;
    public bool visitEveryNodeCenter;
    public bool visitEveryCheckPoint;

    [Rva(0x24795e0)] public RouteData Duplicate() { var copy=new RouteData{motionMode=motionMode,startPosition=new GridPosition(startPosition.row,startPosition.col),endPosition=new GridPosition(endPosition.row,endPosition.col),spawnRandomRange=spawnRandomRange,spawnOffset=spawnOffset,allowDiagonalMove=allowDiagonalMove,visitEveryTileCenter=visitEveryTileCenter,visitEveryNodeCenter=visitEveryNodeCenter,visitEveryCheckPoint=visitEveryCheckPoint};if(checkpoints!=null){copy.checkpoints=new CheckpointData[checkpoints.Length];for(int i=0;i<checkpoints.Length;i++){var cp=checkpoints[i].Duplicate();copy.checkpoints[i]=cp;}}return copy; }
    [Rva(0x24797e0)] public RouteData Duplicate(GridPosition offset) { var copy=new RouteData{motionMode=motionMode,startPosition=new GridPosition(startPosition.row,startPosition.col)+offset,endPosition=new GridPosition(endPosition.row,endPosition.col)+offset,spawnRandomRange=spawnRandomRange,spawnOffset=spawnOffset,allowDiagonalMove=allowDiagonalMove,visitEveryTileCenter=visitEveryTileCenter,visitEveryNodeCenter=visitEveryNodeCenter,visitEveryCheckPoint=visitEveryCheckPoint};if(checkpoints!=null){copy.checkpoints=new CheckpointData[checkpoints.Length];for(int i=0;i<checkpoints.Length;i++){var cp=checkpoints[i].Duplicate();cp.position+=offset;copy.checkpoints[i]=cp;}}return copy; }
    [Rva(0x1caca40)] public RouteData() { allowDiagonalMove=true; }

    public partial class CheckpointData
    {
        public CheckpointType type;
        public float time;
        public GridPosition position;
        public Vector2 reachOffset;
        public bool randomizeReachOffset;
        public float reachDistance;

        [Rva(0x2467630)] public CheckpointData Duplicate() { return new CheckpointData{type=type,time=time,position=new GridPosition(position.row,position.col),reachOffset=reachOffset,randomizeReachOffset=randomizeReachOffset,reachDistance=reachDistance}; }
        [Rva(0x52acc0)] public CheckpointData() {  }
    }
}
