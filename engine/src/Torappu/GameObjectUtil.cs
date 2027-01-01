using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class GameObjectUtil
{
    public static T[] FindAllObjectsInScene<T>() where T : Component { throw new NoImpl(0x0); }
    [Rva(0x6a78c70)] public static Component[] FindComponentsInScene(Type type) { throw new NoImpl(0x6a78c70); }
    public static void FindAllComponentsRecursively<T>(GameObject target, ref List<T> output) where T : Component { throw new NoImpl(0x0); }
    [Rva(0x6a78660)] public static void DestroyAllChildren(Transform transform) { throw new NoImpl(0x6a78660); }
    [Rva(0x6a78830)] public static void Destroy(UnityEngine.Object obj) { throw new NoImpl(0x6a78830); }
    [Rva(0x6a79a90)] public static void SetGameObjectActive(Component comp, bool isActive) { if(comp==null)return;var go=comp.gameObject;if(go!=null&&go.activeSelf!=isActive)go.SetActive(isActive); }
    [Rva(0x6a78740)] public static void DestroyGameObject(Component comp) { throw new NoImpl(0x6a78740); }
    public static Coroutine InvokeAsync<T>(T mono, Action<T> cb, float delay, bool ignoreTimeScale) where T : MonoBehaviour { return mono.StartCoroutine(_InvokeAsync(mono, cb, delay, ignoreTimeScale)); }
    public static Coroutine InvokeAsync<T>(T mono, Action cb, float delay, bool ignoreTimeScale) where T : MonoBehaviour { return mono.StartCoroutine(_InvokeAsync(mono, cb, delay, ignoreTimeScale)); }
    public static IEnumerator _InvokeAsync<T>(T mono, Action<T> cb, float delay, bool ignoreTimeScale) where T : MonoBehaviour { return new _InvokeAsync_d__9<T> { mono = mono, cb = cb, delay = delay, ignoreTimeScale = ignoreTimeScale }; }
    public static IEnumerator _InvokeAsync<T>(T mono, Action cb, float delay, bool ignoreTimeScale) where T : MonoBehaviour { return new _InvokeAsync_d__10<T> { cb = cb, delay = delay, ignoreTimeScale = ignoreTimeScale }; }
    public static Coroutine InvokeEndOfFrame<T>(T mono, Action<T> cb) where T : MonoBehaviour { throw new NoImpl(0x0); }
    public static Coroutine InvokeEndOfFrame<T>(T mono, Action cb) where T : MonoBehaviour { throw new NoImpl(0x0); }
    public static IEnumerator _InvokeEndOfFrame<T>(T mono, Action<T> cb) where T : MonoBehaviour { throw new NoImpl(0x0); }
    public static IEnumerator _InvokeEndOfFrame<T>(T mono, Action cb) where T : MonoBehaviour { throw new NoImpl(0x0); }
    public static Coroutine InvokeNextFrame<T>(T mono, Action<T> cb) where T : MonoBehaviour { throw new NoImpl(0x0); }
    public static Coroutine InvokeNextFrame<T>(T mono, Action cb) where T : MonoBehaviour { throw new NoImpl(0x0); }
    public static IEnumerator _InvokeNextFrame<T>(T mono, Action<T> cb) where T : MonoBehaviour { throw new NoImpl(0x0); }
    public static IEnumerator _InvokeNextFrame<T>(T mono, Action cb) where T : MonoBehaviour { throw new NoImpl(0x0); }
    public static T InstantiateLocal<T>(T prototype, Vector3 position, Quaternion rotation, Transform parent) where T : Component { throw new NoImpl(0x0); }
    public static T InstantiateEnsureOnAwake<T>(T prototype, Transform parent) where T : Component { throw new NoImpl(0x0); }
    [Rva(0x6a79970)] public static void SetActiveIfNecessary(GameObject gameObject, bool isActive) { if(gameObject != null && gameObject.activeSelf != isActive)gameObject.SetActive(isActive); }
    [Rva(0x6a79a00)] public static void SetEnabledIfNecessary(Behaviour behaviour, bool isEnabled) { throw new NoImpl(0x6a79a00); }
    public static T AddComponent<T>(GameObject go, T proto) where T : Component { throw new NoImpl(0x0); }
    public static T EnsureComponent<T>(GameObject go) where T : Component { throw new NoImpl(0x0); }
    public static T EnsureComponent<T>(GameObject go, out bool isNewlyAdded) where T : Component { throw new NoImpl(0x0); }
    [Rva(0x6a78b20)] public static Component EnsureComponent(GameObject go, Type type) { throw new NoImpl(0x6a78b20); }
    [Rva(0x6a78aa0)] public static Component EnsureComponent(GameObject go, Type type, out bool isNewlyAdded) { throw new NoImpl(0x6a78aa0); }
    public static void ClearAllComponent<T>(GameObject go, Func<T, bool> validator, bool allowDestroyingAsset) where T : Component { throw new NoImpl(0x0); }
    [Rva(0x6a78440)] public static void ClearAllChildren(Transform transform, Func<Transform, bool> validator) { throw new NoImpl(0x6a78440); }
    public static void ClearAllComponentsInChildren<T>(GameObject go, bool includeInactive, Func<T, bool> validator) where T : Component { throw new NoImpl(0x0); }
    public static void DisableComponentsInChildren<T>(GameObject go, bool includeInactive, Func<T, bool> validator) where T : Behaviour
    {
        var components = go.GetComponentsInChildren<T>(includeInactive);
        for (int index = 0; index < components.Length; ++index)
            if (validator == null || validator(components[index])) components[index].enabled = false;
    }
    [Rva(0x6a78b80)] public static Transform EnsureSubGameObject(Transform transform, string name) { throw new NoImpl(0x6a78b80); }
    public static T EnsureSubGameObject<T>(Transform transform, string name) where T : Component { throw new NoImpl(0x0); }
    [Rva(0x6a78880)] public static Transform DuplicateAdditionalLayer(string name, Transform transform, bool includeRotationAndScale) { throw new NoImpl(0x6a78880); }
    [Rva(0x6a7a190)] public static Rect TransformRect(Transform transform, Rect rect) { throw new NoImpl(0x6a7a190); }
    [Rva(0x6a79730)] public static Rect InverseTransformRect(Transform transform, Rect rect) { throw new NoImpl(0x6a79730); }
    [Rva(0x6a798f0)] public static string SafeName(GameObject obj) { throw new NoImpl(0x6a798f0); }
    [Rva(0x6a79870)] public static string SafeName(Component component) { throw new NoImpl(0x6a79870); }
    [Rva(0x6a78e80)] public static Transform FindDeepChildContainSubstring(Transform transform, string substr, bool capitalSensitive) { throw new NoImpl(0x6a78e80); }
    [Rva(0x6a79160)] public static Transform[] FindDeepChildrenContainSubstring(Transform transform, string substr, bool capitalSensitive) { throw new NoImpl(0x6a79160); }
    [Rva(0x6a79050)] public static Transform FindDeepChild(Transform transform, string name) { throw new NoImpl(0x6a79050); }
    public static void ForeachComponentWithInterface<TClass, TInterface>(Component comp, Action<TClass, TInterface> cb) where TClass : Component where TInterface : class { throw new NoImpl(0x0); }
    public static void ForeachComponentInChildrenWithInterface<TClass, TInterface>(Component comp, Action<TClass, TInterface> cb, bool includeInactive) where TClass : Component where TInterface : class { throw new NoImpl(0x0); }
    [Rva(0x6a78550)] public static RectTransform CreateUIObject(string name, RectTransform parent) { throw new NoImpl(0x6a78550); }
    [Rva(0x6a79b70)] public static void SetLayerRecursively(GameObject go, int layer) { throw new NoImpl(0x6a79b70); }
    [Rva(0x6a79cc0)] public static void SetStaticRecursively(GameObject go, bool isStatic) { throw new NoImpl(0x6a79cc0); }
    [Rva(0x6a79c10)] public static void SetSortingLayerIDRecursively(GameObject go, int sortingLayerID) { throw new NoImpl(0x6a79c10); }
    [Rva(0x6a78130)] public static void AddSortingLayerOrderRecursively(GameObject go, int delta, bool includeInactive) { throw new NoImpl(0x6a78130); }
    [Rva(0x6a79d60)] public static void ShrinkSortingOrders(IList<Renderer> targets, int baseOrder) { throw new NoImpl(0x6a79d60); }
    [Rva(0x6a7a2d0)] public static void TranverseAllGameObjects(GameObject root, Action<GameObject> callback) { throw new NoImpl(0x6a7a2d0); }
    [Rva(0x6a78330)] public static bool CheckIfAncestor(Transform ancestor, Transform descendant) { throw new NoImpl(0x6a78330); }
    [Rva(0x6a781f0)] public static bool CheckIfAncestor(Transform ancestor, Transform descendant, Func<Transform, bool> breakCallback) { throw new NoImpl(0x6a781f0); }
    [Rva(0x6a7a030)] public static void StopCoroutineNested(MonoBehaviour host, IEnumerator routine) { throw new NoImpl(0x6a7a030); }
    public static T GetComponentInParent<T>(Component self, bool includeInactive) where T : Component { throw new NoImpl(0x0); }
    public static T GetComponentInParent<T>(GameObject self, bool includeInactive) where T : Component { throw new NoImpl(0x0); }
    public static T GetComponentInParent<T>(Transform self, bool includeInactive) where T : Component { throw new NoImpl(0x0); }
    [Rva(0x6a793c0)] public static string GeneratePathFromRoot(GameObject go, Transform rootTrans) { throw new NoImpl(0x6a793c0); }
    [Rva(0x6a79470)] public static string GeneratePathFromRoot(Transform t, Transform rootTrans) { throw new NoImpl(0x6a79470); }
    [Rva(0x6a7a4a0)] public static void _ConstructPathFromRoot(Transform t, Transform rootTrans, ref System.Text.StringBuilder builder) { throw new NoImpl(0x6a7a4a0); }
    // Coroutine state machines, from 0x580c430 and 0x580c2f0
    public sealed class _InvokeAsync_d__9<T> : IEnumerator where T : MonoBehaviour
    {
        public int __1__state; public object __2__current; public bool ignoreTimeScale; public float delay; public Action<T> cb; public T mono; public object Current => __2__current; public void Reset() { throw new NotSupportedException(); }
        public bool MoveNext() { int s = __1__state; if (s == 0) { __1__state = -1; __2__current = ignoreTimeScale ? new WaitForSecondsRealtime(delay) : new WaitForSeconds(delay); __1__state = ignoreTimeScale ? 1 : 2; return true; } if (s == 1 || s == 2) { __1__state = -1; cb(mono); } return false; }
    }
    public sealed class _InvokeAsync_d__10<T> : IEnumerator where T : MonoBehaviour
    {
        public int __1__state; public object __2__current; public bool ignoreTimeScale; public float delay; public Action cb; public object Current => __2__current; public void Reset() { throw new NotSupportedException(); }
        public bool MoveNext() { int s = __1__state; if (s == 0) { __1__state = -1; __2__current = ignoreTimeScale ? new WaitForSecondsRealtime(delay) : new WaitForSeconds(delay); __1__state = ignoreTimeScale ? 1 : 2; return true; } if (s == 1 || s == 2) { __1__state = -1; cb(); } return false; }
    }
}
