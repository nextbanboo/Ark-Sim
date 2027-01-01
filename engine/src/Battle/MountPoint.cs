using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MountPoint : ILocatable
{
    public static MountPoint INVALID;
    public Transform m_transform;
    public ObjectPtr<Entity> m_entity;

    public bool isValid
    {
        [Rva(0x956ce0)] get { return m_entity.isValid; }
    }
    public Entity entity
    {
        [Rva(0x956ae0)] get { return m_entity.Lock(); }
    }
    public Transform transform
    {
        [Rva(0x52e660)] get { return m_transform; }
    }
    public Vector2 mapPosition
    {
        [Rva(0x956dd0)] get { return MapUtil.WorldToMapPos(m_transform.position); }
    }
    public Vector3 mapPositionV3
    {
        [Rva(0x956d20)] get { return MapUtil.WorldToMapPosV3(m_transform.position); }
    }
    public Vector3 worldPosition
    {
        [Rva(0x956e60)] get { return m_transform.position; }
    }
    public GridPosition gridPosition
    {
        [Rva(0x956bd0)] get { return GridPosition.FromVectorPosition(mapPosition); }
    }
    public float height
    {
        [Rva(0x956c40)] get { return -MapUtil.WorldToMapPosV3(m_transform.position).z; }
    }
    public Vector2 faceTo
    {
        [Rva(0x956b20)] get { return Map.instance.transform.InverseTransformDirection(m_transform.up); }
    }
    [Rva(0x956a50)] public MountPoint(Entity entity, Transform transform) { m_transform = transform; m_entity = ObjectPtr.Wrap(entity); }
    static MountPoint() { } // .cctor 0x956980: static data is imported from original memory
    protected MountPoint() { } // Placeholder: for subclasses and for loading snapshots
}
