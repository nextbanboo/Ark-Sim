using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class VisualObject : MonoBehaviour, ILocatable
{
    public Vector2 mapPosition
    {
        [Rva(0xb50630)] get { return transform.localPosition; }
    }
    public Vector3 mapPositionV3
    {
        [Rva(0xb505e0)] get { return transform.localPosition; }
    }
    public Vector3 worldPosition
    {
        [Rva(0xb50740)] get { return transform.position; }
    }
    public float height
    {
        [Rva(0xb50510)] get { return -transform.localPosition.z; }
    }
    public virtual Vector2 faceTo
    {
        [Rva(0xb50430)] get { return transform.up; }
    }
    public virtual GridPosition gridPosition
    {
        [Rva(0xb50470)] get { return GridPosition.FromVectorPosition(transform.localPosition); }
    }
    public float x
    {
        [Rva(0xb50790)] get { throw new NoImpl(0xb50790); }
    }
    public float y
    {
        [Rva(0xb507c0)] get { throw new NoImpl(0xb507c0); }
    }
    public float z
    {
        [Rva(0xb507f0)] get { throw new NoImpl(0xb507f0); }
    }
    public int row
    {
        [Rva(0xb50730)] get { return GridPosition.FromVectorPosition(transform.localPosition).row; }
    }
    public int col
    {
        [Rva(0xb50410)] get { return gridPosition.col; }
    }
    public Rect mapRect
    {
        [Rva(0xb50670)] get { throw new NoImpl(0xb50670); }
    }
    public Bounds mapBounds
    {
        [Rva(0xb50550)] get { throw new NoImpl(0xb50550); }
    }
    [Rva(0xb50240)] public void SetPosition(GridPosition gridPosition) { throw new NoImpl(0xb50240); }
    [Rva(0xb501a0)] public void SetPosition(Vector2 pos) { _AssignLocalPosInternal(new Vector3(pos.x, pos.y, transform.localPosition.z)); }
    [Rva(0xb500c0)] public void SetPositionV3(Vector3 pos) { _AssignLocalPosInternal(pos); }
    [Rva(0xb50120)] public void SetPositionWithHeight(Vector2 pos, float height) { _AssignLocalPosInternal(new Vector3(pos.x, pos.y, -height)); }
    [Rva(0xb50020)] public virtual void SetHeight(float height, bool isInit) { var pos = transform.localPosition; pos.z = -height; _AssignLocalPosInternal(pos); }
    [Rva(0xb50320)] public void TruncateCurrentPos() { throw new NoImpl(0xb50320); }
    [Rva(0xb503b0)] public virtual void _AssignLocalPosInternal(Vector3 localPos) { DeterministicUtil.ProcessVectorByDeterministic(ref localPos); transform.localPosition = localPos; }
    [Rva(0x52c1c0)] public VisualObject() { }
}
