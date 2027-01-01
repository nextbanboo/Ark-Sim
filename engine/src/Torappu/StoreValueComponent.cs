using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class StoreValueComponent : MonoBehaviour
{
    public List<ObjectRef> _objects;
    public List<Value> _values;
    public bool m_isInited;
    public ListDict<string, UnityEngine.Object> m_objectDict;
    public ListDict<string, string> m_strDict;
    public ListDict<string, Vector3> m_vectorDict;
    public ListDict<string, float> m_floatDict;
    public ListDict<string, GetComponentCache> m_compDict;
    public ListDict<string, Color> m_colorDict;
    public ListDict<string, int> m_intDict;
    public object userdata;
    public Bindings m_bindings;

    [Rva(0x1e51560)] public void _RuntimeInitIfNot() { throw new NoImpl(0x1e51560); }
    [Rva(0x1e50b30)] public void _ConvertRuntimeStores() { throw new NoImpl(0x1e50b30); }
    [Rva(0x1e51280)] public Component _GetAsComponent(string key, Type componentType) { throw new NoImpl(0x1e51280); }
    [Rva(0x1e50770)] public static float StrToFloat(string str) { throw new NoImpl(0x1e50770); }
    [Rva(0x1e50800)] public static int StrToInt(string str) { throw new NoImpl(0x1e50800); }
    [Rva(0x1e50890)] public static Vector3 StrToVector3(string str) { throw new NoImpl(0x1e50890); }
    [Rva(0x1e50a20)] public static string Vector3ToStr(Vector3 vector) { throw new NoImpl(0x1e50a20); }
    [Rva(0x1e50630)] public static Color StrToColor(string str) { throw new NoImpl(0x1e50630); }
    [Rva(0x1e50110)] public static string ColorToStr(Color color) { throw new NoImpl(0x1e50110); }
    public TBindings GetOrCreateBindings<TBindings>() where TBindings : Bindings, new() { throw new NoImpl(0x0); }
    [Rva(0x1e50490)] public string GetString(string key, bool allowNotFound) { throw new NoImpl(0x1e50490); }
    [Rva(0x1e503d0)] public int GetInt(string key, bool allowNotFound) { throw new NoImpl(0x1e503d0); }
    [Rva(0x1e50310)] public float GetFloat(string key, bool allowNotFound) { throw new NoImpl(0x1e50310); }
    public TObj GetObject<TObj>(string key, bool allowNotFound) where TObj : UnityEngine.Object { throw new NoImpl(0x0); }
    [Rva(0x1e50550)] public Vector3 GetVector3(string key, bool allowNotFound) { throw new NoImpl(0x1e50550); }
    [Rva(0x1e50240)] public Color GetColor(string key, bool allowNotFound) { throw new NoImpl(0x1e50240); }
    [Rva(0x1e501d0)] public ObjectEnumerator EnumerateObjects() { throw new NoImpl(0x1e501d0); }
    public T _GetValue<T>(ListDict<string, T> dict, string key, bool allowNotFound) { throw new NoImpl(0x0); }
    [Rva(0x1e510f0)] public void _ErrorOnKeyNotFound(string key, Type type) { throw new NoImpl(0x1e510f0); }
    [Rva(0x1e515d0)] public StoreValueComponent() { throw new NoImpl(0x1e515d0); }

    public partial struct ObjectRef
    {
        public string key;
        public UnityEngine.Object value;

        [Rva(0x1e4a560)] public bool IsEmpty() { throw new NoImpl(0x1e4a560); }
    }

    public enum ValueType
    {
        STRING = 0,
        VECTOR3 = 1,
        FLOAT = 2,
        INT = 3,
        COLOR = 4,
    }

    public partial struct Value
    {
        public string key;
        public string value;
        public ValueType type;

        [Rva(0x1b6e7a0)] public bool IsEmpty() { throw new NoImpl(0x1b6e7a0); }
    }

    public partial struct ObjectEnumerator
    {
        public StoreValueComponent m_target;

        [Rva(0x877ac0)] public ObjectEnumerator(StoreValueComponent target) : this() { throw new NoImpl(0x877ac0); }
        [Rva(0x1e4a480)] public List<KeyValuePair<string, UnityEngine.Object>>.Enumerator GetEnumerator() { throw new NoImpl(0x1e4a480); }
    }

    public abstract partial class Bindings
    {
        public abstract void Bind(StoreValueComponent store);
        [Rva(0x52acc0)] public Bindings() { }
    }
}
