using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class MapUtil
{
    public const float ALMOST_VERTICAL_THRESHOLD = 0.991999984f;
    public const float SIMILAR_THRESHOLD = 0.899999976f;
    public static List<GridPosition> s_sharedGridPositions;
    public static HashSet<Tile> s_bfsVisited;
    public static Queue<Tile> s_bfsQueue;
    public static List<Tile> s_bfsResult;

    [Rva(0xb79b60)] public static SharedConsts.Direction GetFourWayDirection(GridPosition dir) { for(int i=0;i<4;++i)if(GridPosition.GRID_FOUR_WAYS[i]==dir)return (SharedConsts.Direction)i;throw new ArgumentException("Direction "+dir.ToString()+"is not in FOUR_WAYS."); }
    [Rva(0xb7a750)] public static SharedConsts.Direction InverseDirection(SharedConsts.Direction direction) { throw new NoImpl(0xb7a750); }
    [Rva(0xb79cc0)] public static List<GridPosition> GetGridPositionsAlongTheDirection(List<GridPosition> collection, GridPosition pos, SharedConsts.Direction dir, bool includePos) { throw new NoImpl(0xb79cc0); }
    [Rva(0xb79450)] public static void FaceTo2d(Transform transform, Vector2 direction)
    {
        float angle = UnityEngine._Crt.Atan2f(direction.y, direction.x) * 57.29578f - 90f;
        transform.localRotation = Quaternion.Internal_FromEulerRad(new Vector3(0f, 0f, angle * 0.017453292f));
    }
    [Rva(0xb79610)] public static void FaceTo3dUpwardMajor(Transform transform, Vector3 yUpward, Vector3 zForward) { var right=Vector3.Cross(yUpward,zForward);var forward=Vector3.Cross(right,yUpward);transform.localRotation=Quaternion.LookRotation(forward,yUpward); }
    [Rva(0xb794f0)] public static void FaceTo3dForwardMajor(Transform transform, Vector3 yUpward, Vector3 zForward) { throw new NoImpl(0xb794f0); }
    [Rva(0xb79730)] public static void FaceToWithCameraForward(Transform transform, Vector3 direction, bool exactMatchForward)
    {
        Vector3 cameraForward = CameraController.instance.camera.transform.forward;
        if (exactMatchForward)
            transform.localRotation = Quaternion.LookRotation(cameraForward, Vector3.Cross(Vector3.Cross(cameraForward, direction), cameraForward));
        else
            transform.localRotation = Quaternion.LookRotation(Vector3.Cross(Vector3.Cross(direction, cameraForward), direction), direction);
    }
    [Rva(0xb79a50)] public static void Flip(Transform transform) { throw new NoImpl(0xb79a50); }
    [Rva(0xb7aea0)] public static SharedConsts.Direction ParseDirection(Vector2 direction, float addonToLOrR) { Vector2 n = direction.normalized; var ways = SharedConsts.FOUR_WAYS; float best = n.y * ways[0].y + n.x * ways[0].x; int bestIndex = 0; for (int i = 1; i < 4; ++i) { float dot = n.y * ways[i].y + n.x * ways[i].x + (i & 1) * addonToLOrR; if (best < dot) { bestIndex = i; best = dot; } } return (SharedConsts.Direction)bestIndex; }
    [Rva(0xb7aa60)] public static SharedConsts.EightWaysDirection ParseDirectionByEightWays(Vector2 direction) { throw new NoImpl(0xb7aa60); }
    [Rva(0xb7ad30)] public static SharedConsts.Direction ParseDirectionStrict(Vector2 direction) { throw new NoImpl(0xb7ad30); }
    [Rva(0xb7a9a0)] public static Vector2 NormalizeDirectionToFourWays(Vector2 direction) { throw new NoImpl(0xb7a9a0); }
    [Rva(0xb79b40)] public static SharedConsts.Direction GetDeltaDirection(SharedConsts.Direction from, SharedConsts.Direction to) { return (SharedConsts.Direction)(((int)to-(int)from+4)%4); }
    [Rva(0xb79ab0)] public static float GetDeltaAngle(SharedConsts.Direction from, float toAngle) { throw new NoImpl(0xb79ab0); }
    [Rva(0xb7a850)] public static bool IsAlmostZero(Vector3 pos, float tolerance) { return MathF.Abs(pos.x)<=tolerance && MathF.Abs(pos.y)<=tolerance && MathF.Abs(pos.z)<=tolerance; }
    [Rva(0xb7c110)] public static Vector2 WorldToMapPos(Vector3 worldPos) { return Map.instance.WorldToMapPosition(worldPos); }
    [Rva(0xb7c080)] public static Vector3 WorldToMapPosV3(Vector3 worldPos) { return Map.instance.WorldToMapPositionV3(worldPos); }
    [Rva(0xb7a920)] public static Vector3 MapToWorldPos(Vector2 mapPos) { return Map.instance.MapToWorldPosition(mapPos); }
    [Rva(0xb7a890)] public static Vector3 MapToWorldPosV3(Vector3 mapPos) { return Map.instance.MapToWorldPositionV3(mapPos); }
    [Rva(0xb79290)] public static bool CheckClockwise(SharedConsts.Direction lhs, SharedConsts.Direction rhs) { var a = SharedConsts.FOUR_WAYS[(int)lhs]; var b = SharedConsts.FOUR_WAYS[(int)rhs]; return b.y * a.x - b.x * a.y <= 0f; }
    [Rva(0xb793a0)] public static float CrossV2(Vector2 lhs, Vector2 rhs) { throw new NoImpl(0xb793a0); }
    [Rva(0xb7a640)] public static bool InArea(Vector2 p, Vector2 pointA, Vector2 pointB) { throw new NoImpl(0xb7a640); }
    [Rva(0xb7a6b0)] public static bool InBounds(Vector2 p, Bounds bounds) { return bounds.min.x<=p.x && p.x<=bounds.max.x && bounds.min.y<=p.y && p.y<=bounds.max.y; }
    [Rva(0xb7a0e0)] public static Vector2 GetPerpendiculaV2(Vector2 p) { throw new NoImpl(0xb7a0e0); }
    [Rva(0xb793d0)] public static Vector2 ExtendToMinLength(Vector2 p, float minLength) { throw new NoImpl(0xb793d0); }
    [Rva(0xb79220)] public static bool CheckAlmostVertical(Vector2 normalizedDir) { return ALMOST_VERTICAL_THRESHOLD < MathF.Abs(Vector2.up.y * normalizedDir.y + Vector2.up.x * normalizedDir.x); }
    [Rva(0xb7b960)] public static bool SimilarDirection(Vector2 normalizedA, Vector2 normalizedB) { return SIMILAR_THRESHOLD < normalizedB.y * normalizedA.y + normalizedB.x * normalizedA.x; }
    [Rva(0xb7a520)] public static bool GetTileHightByMapPosition(Vector3 mapPos, out float result) { var pos=GridPosition.FromVectorPosition(new Vector2(mapPos.x,mapPos.y));if(Map.instance.TryGetTile(pos,out var t)&&t!=null){result=t.height;return true;}result=0f;return false; }
    [Rva(0xb7b9a0)] public static bool TryGetFarthestTilePositionAlongTheDirection(GridPosition startGridPos, SharedConsts.Direction direction, out GridPosition endGridPos, List<string> tileKeyList) { throw new NoImpl(0xb7b9a0); }
    [Rva(0xb7a3a0)] public static List<Tile> GetSurroundTile(GridPosition anchorPos) { throw new NoImpl(0xb7a3a0); }
    [Rva(0xb7b0a0)] public static Tile SearchNearestAccessibleTile(Enemy enemy, Func<Tile, bool> conditionChecker) { throw new NoImpl(0xb7b0a0); }
    [Rva(0xb7c180)] public static bool _IsTilePassable(Tile tile, Enemy enemy) { throw new NoImpl(0xb7c180); }
    [Rva(0xb7a110)] public static List<Tile> GetSurroundEightTiles(GridPosition anchorPos) { throw new NoImpl(0xb7a110); }
    static MapUtil() { } // .cctor 0xb7c2e0: static data is imported from original memory
}
