using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CoroutineSimulator
{
    public ulong m_uidCounter;
    public Dictionary<InternalId, RuntimeHandler> m_pendingDict;
    public List<RuntimeHandler> m_pendingList;
    public List<RuntimeHandler> m_cachedList;

    [Rva(0x691460)] public void SimulateTick() { throw new NoImpl(0x691460); }
    [Rva(0x6913e0)] public void Reset() { throw new NoImpl(0x6913e0); }
    [Rva(0x6915e0)] public InternalId StartCoroutine(MonoBehaviour mono, IEnumerator routine) { throw new NoImpl(0x6915e0); }
    [Rva(0x691960)] public bool StopCoroutine(InternalId id) { throw new NoImpl(0x691960); }
    [Rva(0x691810)] public void StopAllCoroutines(MonoBehaviour mono) { throw new NoImpl(0x691810); }
    [Rva(0x691a60)] public CoroutineSimulator() { throw new NoImpl(0x691a60); }

    public partial struct InternalId : IComparable<InternalId>
    {
        public static InternalId INVALID;
        public ulong uid;

        public bool isInvalid
        {
            [Rva(0x691d60)] get { throw new NoImpl(0x691d60); }
        }
        [Rva(0x691d50)] public InternalId(ulong uid_) : this() { uid = uid_; }
        [Rva(0x691d00)] public int CompareTo(InternalId other) { throw new NoImpl(0x691d00); }
        static InternalId() { } // .cctor 0x691d10: static data is imported from original memory
    }

    public partial class RuntimeHandler
    {
        public InternalId m_id;
        public MonoBehaviour m_fakeHost;
        public Stack<Routine> m_routines;

        public InternalId id
        {
            [Rva(0x52e660)] get { return m_id; }
        }
        public MonoBehaviour fakeHost
        {
            [Rva(0x523c50)] get { return m_fakeHost; }
        }
        [Rva(0x6935d0)] public RuntimeHandler(InternalId id, MonoBehaviour fakeHost, IEnumerator routine) { throw new NoImpl(0x6935d0); }
        [Rva(0x693550)] public void Stop() { throw new NoImpl(0x693550); }
        [Rva(0x6931a0)] public bool IsFinished() { throw new NoImpl(0x6931a0); }
        [Rva(0x693250)] public bool MoveNext() { throw new NoImpl(0x693250); }
        protected RuntimeHandler() { } // Placeholder: for subclasses and for loading snapshots

        public partial struct Routine
        {
            public bool firstTouch;
            public IEnumerator enumerator;

            [Rva(0x693190)] public Routine(IEnumerator enumerator_) : this() { throw new NoImpl(0x693190); }
        }
    }
}
