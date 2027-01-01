using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Transform : Component, IEnumerable
{
    public Vector3 position
    {
        [Rva(0x6ee91a0)] get { return _World(); }
        [Rva(0x6ee99f0)] set { _Lp(_Down(_parent, value)); }
    }
    public Vector3 localPosition
    {
        [Rva(0x6ee8e70)] get { return _lp; }
        [Rva(0x6ee9750)] set { _Lp(value); }
    }
    public Vector3 eulerAngles
    {
        [Rva(0x6ee8af0)] get { return rotation.eulerAngles; }
        [Rva(0x6ee9520)] set { rotation = Quaternion.Euler(value); }
    }
    public Vector3 localEulerAngles
    {
        [Rva(0x6ee8d50)] get { return _lr.eulerAngles; }
        [Rva(0x6ee9670)] set { localRotation = Quaternion.Euler(value); }
    }
    public Vector3 right
    {
        [Rva(0x6ee91f0)] get { return rotation * Vector3.right; }
        [Rva(0x6ee9a40)] set { throw new NoImpl(0x6ee9a40); }
    }
    public Vector3 up
    {
        [Rva(0x6ee9360)] get { return rotation * Vector3.up; }
        [Rva(0x6ee9b90)] set { throw new NoImpl(0x6ee9b90); }
    }
    public Vector3 forward
    {
        [Rva(0x6ee8bc0)] get { return rotation * Vector3.forward; }
        [Rva(0x6ee95b0)] set { throw new NoImpl(0x6ee95b0); }
    }
    public Quaternion rotation
    {
        [Rva(0x6ee9310)] get { return _WorldRot(); }
        [Rva(0x6ee9b40)] set { _Lr(_Trs.Q(_Trs.Norm(_Trs.RotDown(_parent, _Trs.Of(value))))); }
    }
    public Quaternion localRotation
    {
        [Rva(0x6ee8f10)] get { return _lr; }
        [Rva(0x6ee97f0)] set { _Lr(_Trs.Q(_Trs.Norm(_Trs.Of(value)))); }
    }
    public RotationOrder rotationOrder
    {
        [Rva(0x6ee6460)] get { throw new NoImpl(0x6ee6460); }
        [Rva(0x6ee7fe0)] set { throw new NoImpl(0x6ee7fe0); }
    }
    public Vector3 localScale
    {
        [Rva(0x6ee8fb0)] get { return _ls; }
        [Rva(0x6ee9890)] set { if (_Same(_ls, value)) return; _World2D.Edit(this); _rv = _ver; _mok = 0; _ls = value; }
    }
    public Transform parent
    {
        [Rva(0x6ee6380)] get { return _parent; }
        [Rva(0x6ee98e0)] set { SetParent(value, true); }
    }
    public Transform parentInternal
    {
        [Rva(0x6ee6380)] get { return _parent; }
        [Rva(0x6ee7e70)] set { SetParent(value, true); }
    }
    public Matrix4x4 worldToLocalMatrix
    {
        [Rva(0x6ee9480)] get { throw new NoImpl(0x6ee9480); }
    }
    public Matrix4x4 localToWorldMatrix
    {
        [Rva(0x6ee9050)] get { throw new NoImpl(0x6ee9050); }
    }
    public Transform root
    {
        [Rva(0x6ee6420)] get { var t = this; while (t._parent is not null) t = t._parent; return t; }
    }
    public int childCount
    {
        [Rva(0x6ee8ab0)] get { return _children == null ? 0 : _children.Count; }
    }
    public Vector3 lossyScale
    {
        [Rva(0x6ee9100)] get { return _Trs.Lossy(this); }
    }
    public bool hasChanged
    {
        [Rva(0x6ee8c90)] get { throw new NoImpl(0x6ee8c90); }
        [Rva(0x6ee9620)] set { throw new NoImpl(0x6ee9620); }
    }
    public int hierarchyCapacity
    {
        [Rva(0x6ee8cd0)] get { throw new NoImpl(0x6ee8cd0); }
        [Rva(0x6ee94e0)] set { throw new NoImpl(0x6ee94e0); }
    }
    public int hierarchyCount
    {
        [Rva(0x6ee8d10)] get { throw new NoImpl(0x6ee8d10); }
    }
    public bool constrainProportionsScale
    {
        [Rva(0x6ee69e0)] get { throw new NoImpl(0x6ee69e0); }
        [Rva(0x6ee7c00)] set { throw new NoImpl(0x6ee7c00); }
    }
    [Rva(0x6ecce70)] public Transform() { throw new NoImpl(0x6ecce70); }
    [Rva(0x6ee62c0)] public Vector3 GetLocalEulerAngles(RotationOrder order) { throw new NoImpl(0x6ee62c0); }
    [Rva(0x6ee7cb0)] public void SetLocalEulerAngles(Vector3 euler, RotationOrder order) { throw new NoImpl(0x6ee7cb0); }
    [Rva(0x6ee7d60)] public void SetLocalEulerHint(Vector3 euler) { throw new NoImpl(0x6ee7d60); }
    [Rva(0x6ee6460)] public int GetRotationOrderInternal() { throw new NoImpl(0x6ee6460); }
    [Rva(0x6ee7fe0)] public void SetRotationOrderInternal(RotationOrder rotationOrder) { throw new NoImpl(0x6ee7fe0); }
    [Rva(0x6ee6380)] public Transform GetParent() { return _parent; }
    [Rva(0x6ee7e70)] public void SetParent(Transform p) { SetParent(p, true); }
    [Rva(0x6ee7ec0)] public void SetParent(Transform parent, bool worldPositionStays) { _World2D.Edit(this); _SetParent(parent, worldPositionStays); }
    [Rva(0x6ee7f80)] public void SetPositionAndRotation(Vector3 position, Quaternion rotation) { _Lp(_Trs.V3(_Trs.PosDown(_parent, _Trs.Of(position)))); _Lr(_Trs.Q(_Trs.Norm(_Trs.RotDown(_parent, _Trs.Of(rotation))))); }
    [Rva(0x6ee7e10)] public void SetLocalPositionAndRotation(Vector3 localPosition, Quaternion localRotation) { _Lp(localPosition); _Lr(_Trs.Q(_Trs.Norm(_Trs.Of(localRotation)))); }
    [Rva(0x6ee63c0)] public void GetPositionAndRotation(out Vector3 position, out Quaternion rotation) { position = this.position; rotation = this.rotation; }
    [Rva(0x6ee6320)] public void GetLocalPositionAndRotation(out Vector3 localPosition, out Quaternion localRotation) { localPosition = _lp; localRotation = _lr; }
    [Rva(0x6ee87d0)] public void Translate(Vector3 translation, Space relativeTo) { throw new NoImpl(0x6ee87d0); }
    [Rva(0x6ee8450)] public void Translate(Vector3 translation) { throw new NoImpl(0x6ee8450); }
    [Rva(0x6ee8960)] public void Translate(float x, float y, float z, Space relativeTo) { throw new NoImpl(0x6ee8960); }
    [Rva(0x6ee8990)] public void Translate(float x, float y, float z) { throw new NoImpl(0x6ee8990); }
    [Rva(0x6ee8550)] public void Translate(Vector3 translation, Transform relativeTo) { throw new NoImpl(0x6ee8550); }
    [Rva(0x6ee87a0)] public void Translate(float x, float y, float z, Transform relativeTo) { throw new NoImpl(0x6ee87a0); }
    [Rva(0x6ee7560)] public void Rotate(Vector3 eulers, Space relativeTo) { throw new NoImpl(0x6ee7560); }
    [Rva(0x6ee72a0)] public void Rotate(Vector3 eulers) { throw new NoImpl(0x6ee72a0); }
    [Rva(0x6ee7b10)] public void Rotate(float xAngle, float yAngle, float zAngle, Space relativeTo) { throw new NoImpl(0x6ee7b10); }
    [Rva(0x6ee7530)] public void Rotate(float xAngle, float yAngle, float zAngle) { throw new NoImpl(0x6ee7530); }
    [Rva(0x6ee6f20)] public void RotateAroundInternal(Vector3 axis, float angle) { _Lr(_Trs.Q(_Trs.Turn(this, _Trs.Of(axis), angle))); }
    [Rva(0x6ee73d0)] public void Rotate(Vector3 axis, float angle, Space relativeTo) { throw new NoImpl(0x6ee73d0); }
    [Rva(0x6ee72d0)] public void Rotate(Vector3 axis, float angle) { throw new NoImpl(0x6ee72d0); }
    [Rva(0x6ee70a0)] public void RotateAround(Vector3 point, Vector3 axis, float angle) { var q = Quaternion.AngleAxis(angle, axis); position = point + q * (position - point); RotateAroundInternal(axis, angle * Mathf.Deg2Rad); }
    [Rva(0x6ee6c50)] public void LookAt(Transform target, Vector3 worldUp) { throw new NoImpl(0x6ee6c50); }
    [Rva(0x6ee6a60)] public void LookAt(Transform target) { throw new NoImpl(0x6ee6a60); }
    [Rva(0x6ee6be0)] public void LookAt(Vector3 worldPosition, Vector3 worldUp) { throw new NoImpl(0x6ee6be0); }
    [Rva(0x6ee6dc0)] public void LookAt(Vector3 worldPosition) { throw new NoImpl(0x6ee6dc0); }
    [Rva(0x6ee6540)] public void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp) { throw new NoImpl(0x6ee6540); }
    [Rva(0x6ee80c0)] public Vector3 TransformDirection(Vector3 direction) { return _UpDir(this, direction); }
    [Rva(0x6ee8120)] public Vector3 TransformDirection(float x, float y, float z) { return TransformDirection(new Vector3(x, y, z)); }
    [Rva(0x6ee6600)] public Vector3 InverseTransformDirection(Vector3 direction) { return _DownDir(this, direction, false); }
    [Rva(0x6ee6660)] public Vector3 InverseTransformDirection(float x, float y, float z) { return _DownDir(this, new Vector3(x, y, z), false); }
    [Rva(0x6ee83f0)] public Vector3 TransformVector(Vector3 vector) { return _UpVec(this, vector); }
    [Rva(0x6ee8360)] public Vector3 TransformVector(float x, float y, float z) { return _UpVec(this, new Vector3(x, y, z)); }
    [Rva(0x6ee6930)] public Vector3 InverseTransformVector(Vector3 vector) { throw new NoImpl(0x6ee6930); }
    [Rva(0x6ee68a0)] public Vector3 InverseTransformVector(float x, float y, float z) { throw new NoImpl(0x6ee68a0); }
    [Rva(0x6ee8210)] public Vector3 TransformPoint(Vector3 position) { return _Up(this, position); }
    [Rva(0x6ee8270)] public Vector3 TransformPoint(float x, float y, float z) { return TransformPoint(new Vector3(x, y, z)); }
    [Rva(0x6ee67e0)] public Vector3 InverseTransformPoint(Vector3 position) { return _Down(this, position); }
    [Rva(0x6ee6750)] public Vector3 InverseTransformPoint(float x, float y, float z) { return InverseTransformPoint(new Vector3(x, y, z)); }
    [Rva(0x6ee6420)] public Transform GetRoot() { var t = this; while (t._parent is not null) t = t._parent; return t; }
    [Rva(0x6ee6030)] public void DetachChildren() { throw new NoImpl(0x6ee6030); }
    [Rva(0x6ee7b80)] public void SetAsFirstSibling() { _Sibling(0); }
    [Rva(0x6ee7bc0)] public void SetAsLastSibling() { _Sibling(int.MaxValue); }
    [Rva(0x6ee8020)] public void SetSiblingIndex(int index) { _World2D.Edit(this); _Sibling(index); }
    [Rva(0x6ee6e60)] public void MoveAfterSibling(Transform transform, bool notifyEditorAndMarkDirty) { throw new NoImpl(0x6ee6e60); }
    [Rva(0x6ee64a0)] public int GetSiblingIndex() { return _parent is null ? 0 : _parent._children.IndexOf(this); }
    [Rva(0x6ee6110)] public static Transform FindRelativeTransformWithPath(Transform transform, string path, bool isActiveOnly) { throw new NoImpl(0x6ee6110); }
    [Rva(0x6ee6070)] public Transform Find(string n) { throw new NoImpl(0x6ee6070); }
    [Rva(0x6ee7b40)] public void SendTransformChangedScale() { throw new NoImpl(0x6ee7b40); }
    [Rva(0x6ee6990)] public bool IsChildOf(Transform parent) { for (var t = this; t is not null; t = t._parent) if (ReferenceEquals(t, parent)) return true; return false; }
    [Rva(0x6ee6070)] public Transform FindChild(string n) { throw new NoImpl(0x6ee6070); }
    [Rva(0x6ee61f0)] public IEnumerator GetEnumerator() { return new Enumerator(this); }
    [Rva(0x6ee7240)] public void RotateAround(Vector3 axis, float angle) { throw new NoImpl(0x6ee7240); }
    [Rva(0x6ee6fe0)] public void RotateAroundLocal(Vector3 axis, float angle) { throw new NoImpl(0x6ee6fe0); }
    [Rva(0x6ee61b0)] public Transform GetChild(int index) { return _children[index]; }
    [Rva(0x6ee6170)] public int GetChildCount() { return childCount; }
    [Rva(0x6ee8cd0)] public int internal_getHierarchyCapacity() { throw new NoImpl(0x6ee8cd0); }
    [Rva(0x6ee94e0)] public void internal_setHierarchyCapacity(int value) { throw new NoImpl(0x6ee94e0); }
    [Rva(0x6ee8d10)] public int internal_getHierarchyCount() { throw new NoImpl(0x6ee8d10); }
    [Rva(0x6ee6a20)] public bool IsNonUniformScaleTransform() { throw new NoImpl(0x6ee6a20); }
    [Rva(0x6ee7c00)] public void SetConstrainProportionsScale(bool isLinked) { throw new NoImpl(0x6ee7c00); }
    [Rva(0x6ee69e0)] public bool IsConstrainProportionsScale() { throw new NoImpl(0x6ee69e0); }

    public partial class Enumerator : IEnumerator
    {
        public Transform outer;
        public int currentIndex;

        public object Current
        {
            [Rva(0x6ecf6f0)] get { return outer.GetChild(currentIndex); }
        }
        [Rva(0x5e5ce50)] public Enumerator(Transform outer) { currentIndex = -1; this.outer = outer; }
        [Rva(0x6ecf690)] public bool MoveNext() { return ++currentIndex < outer.childCount; }
        [Rva(0x49bdf30)] public void Reset() { currentIndex = -1; }
        protected Enumerator() { } // Placeholder: for subclasses and for loading snapshots
    }
}
