using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FullInspector;

public abstract partial class fiValue<T> : FullInspector.Internal.fiValueProxyEditor, FullInspector.Internal.fiIValueProxyAPI, ISerializationCallbackReceiver
{
    public T Value;
    public string SerializedState;
    public List<UnityEngine.Object> SerializedObjectReferences;

    object FullInspector.Internal.fiIValueProxyAPI.Value
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    void ISerializationCallbackReceiver.OnBeforeSerialize() { throw new NoImpl(0x0); }
    void ISerializationCallbackReceiver.OnAfterDeserialize() { throw new NoImpl(0x0); }
    void FullInspector.Internal.fiIValueProxyAPI.SaveState() { throw new NoImpl(0x0); }
    void FullInspector.Internal.fiIValueProxyAPI.LoadState() { throw new NoImpl(0x0); }
    public void Serialize() { throw new NoImpl(0x0); }
    public void Deserialize() { throw new NoImpl(0x0); }
    public fiValue() { }
}
