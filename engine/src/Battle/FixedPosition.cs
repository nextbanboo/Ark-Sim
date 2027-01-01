using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct FixedPosition : ILocatable
{
    public Vector2 mapPosition
    {
        [Rva(0x75f3c0)] get { return mapPositionV3; }
    }
    public Vector3 mapPositionV3 { get; set; }
    public Vector3 worldPosition { get; set; }
    public GridPosition gridPosition { get; set; }
    public Vector2 faceTo { get; set; }
    public float height
    {
        [Rva(0x75f380)] get { return -mapPositionV3.z; }
    }
    [Rva(0x75eec0)] public FixedPosition(Vector2 mapPos) : this() { this=new FixedPosition(mapPos,Vector2.zero,0f); }
    [Rva(0x75ef40)] public FixedPosition(Vector2 mapPos, Vector2 faceTo) : this() { this=new FixedPosition(mapPos,faceTo,0f); }
    [Rva(0x75eca0)] public FixedPosition(Vector3 mapPos) : this() { this=new FixedPosition(new Vector2(mapPos.x,mapPos.y),Vector2.zero,-mapPos.z); }
    [Rva(0x75ec60)] public FixedPosition(Vector3 mapPos, Vector2 faceTo) : this() { this=new FixedPosition(new Vector2(mapPos.x,mapPos.y),faceTo,-mapPos.z); }
    [Rva(0x75f230)] public FixedPosition(Vector2 mapPos, Vector2 faceTo, float height) : this() { mapPositionV3=new Vector3(mapPos.x,mapPos.y,-height);worldPosition=MapUtil.MapToWorldPosV3(mapPositionV3);var grid=GridPosition.FromVectorPosition(mapPos);this.faceTo=faceTo;gridPosition=grid; }
    [Rva(0x75ed40)] public FixedPosition(ILocatable locatable) : this() { this=new FixedPosition(locatable,locatable.faceTo); }
    [Rva(0x75ef60)] public FixedPosition(ILocatable locatable, Vector2 faceTo) : this() { mapPositionV3=locatable.mapPositionV3;worldPosition=locatable.worldPosition;gridPosition=locatable.gridPosition;this.faceTo=faceTo; }
    [Rva(0x75eb50)] public static FixedPosition FromWorldPosition(Vector3 worldPos) { return FromWorldPosition(worldPos,Vector2.zero); }
    [Rva(0x75e9c0)] public static FixedPosition FromWorldPosition(Vector3 worldPos, Vector2 faceTo) { var p=MapUtil.WorldToMapPosV3(worldPos);return new FixedPosition(new Vector2(p.x,p.y),faceTo,-p.z); }
    [Rva(0x75ea90)] public static FixedPosition FromWorldPosition(Vector3 worldPos, Vector2 faceTo, float height) { return new FixedPosition(MapUtil.WorldToMapPos(worldPos),faceTo,height); }
}
