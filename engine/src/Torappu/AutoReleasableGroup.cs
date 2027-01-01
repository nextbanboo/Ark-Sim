using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AutoReleasableGroup : IDisposable
{
    public Hypergryph.ToolKits.GenericPool<List<Entry>>.Ref m_activeEntries;

    [Rva(0x6a573b0)] public bool IsDisposed() { throw new NoImpl(0x6a573b0); }
    [Rva(0x6a581f0)] public AutoReleasableGroup() { throw new NoImpl(0x6a581f0); }
    [Rva(0x6a57310)] public void Dispose() { throw new NoImpl(0x6a57310); }
    [Rva(0x6a577c0)] public void TrackImpl(EntryType type, object target) { throw new NoImpl(0x6a577c0); }
    [Rva(0x6a57a00)] public void UntrackImpl(object target) { throw new NoImpl(0x6a57a00); }
    [Rva(0x6a57b60)] public static Entry _FindEntry(List<Entry> activeList, object target) { throw new NoImpl(0x6a57b60); }
    [Rva(0x6a57b00)] public Entry _CreateEntry() { throw new NoImpl(0x6a57b00); }
    [Rva(0x6a57f10)] public void _UntrackInactiveEntries() { throw new NoImpl(0x6a57f10); }
    [Rva(0x6a57cb0)] public static void _ReleaseAllEntries(List<Entry> entries) { throw new NoImpl(0x6a57cb0); }
    [Rva(0x6a57180)] public static bool CheckEntryAlive(EntryType type, object target) { throw new NoImpl(0x6a57180); }
    [Rva(0x6a575a0)] public static void ReleaseEntry(EntryType type, object target) { throw new NoImpl(0x6a575a0); }
    [Rva(0x6a576d0)] public void StartCoroutine(IEnumerator routine) { throw new NoImpl(0x6a576d0); }
    [Rva(0x6a57520)] public void ReleaseCoroutine(IEnumerator routine) { throw new NoImpl(0x6a57520); }
    [Rva(0x6a57900)] public void Track(DG.Tweening.Tween tween) { throw new NoImpl(0x6a57900); }
    [Rva(0x6a57420)] public void KillAndUntrack(DG.Tweening.Tween tween) { throw new NoImpl(0x6a57420); }
    [Rva(0x6a57980)] public void Track(ICustom custom) { throw new NoImpl(0x6a57980); }
    [Rva(0x6a574a0)] public void ReleaseAndUntrack(ICustom custom) { throw new NoImpl(0x6a574a0); }

    public partial interface ICustom
    {
        bool CheckActive();
        void Release();
    }

    public enum EntryType
    {
        NONE = 0,
        TWEEN = 1,
        COROUTINE = 2,
        CUSTOM = 3,
    }

    public partial class Entry
    {
        public EntryType type;
        public WeakReference targetRef;

        [Rva(0x6a58fc0)] public void Reset() { throw new NoImpl(0x6a58fc0); }
        [Rva(0x6a58ff0)] public Entry() { throw new NoImpl(0x6a58ff0); }
    }
}
