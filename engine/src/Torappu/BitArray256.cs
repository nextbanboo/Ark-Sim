using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct BitArray256
{
    public ulong data1;
    public ulong data2;
    public ulong data3;
    public ulong data4;
    public const ulong DEBRUIJN64 = 157587932685088877;
    public static int[] s_deBruijnTrailingZero64;

    public uint capacity
    {
        [Rva(0x6a58b00)] get { return 256; }
    }
    public bool allFalse
    {
        [Rva(0x6a58ac0)] get { throw new NoImpl(0x6a58ac0); }
    }
    public bool allTrue
    {
        [Rva(0x6a58ae0)] get { throw new NoImpl(0x6a58ae0); }
    }
    public string humanizedData
    {
        [Rva(0x6a58b10)] get { throw new NoImpl(0x6a58b10); }
    }
    public bool this[byte index]
    {
        [Rva(0x6a58a10)] get { return GetBool(index); }
        [Rva(0x6a58f50)] set { SetBool(index,value); }
    }
    [Rva(0x445c910)] public BitArray256(ulong initValue1, ulong initValue2, ulong initValue3, ulong initValue4) : this() { data1=initValue1; data2=initValue2; data3=initValue3; data4=initValue4; }
    [Rva(0x6a587d0)] public BitArray256(IList<uint> bitIndexTrue) : this() { throw new NoImpl(0x6a587d0); }
    [Rva(0x6a58f20)] public static BitArray256 operator ~(BitArray256 a) { throw new NoImpl(0x6a58f20); }
    [Rva(0x6a58e60)] public static BitArray256 operator |(BitArray256 a, BitArray256 b) { throw new NoImpl(0x6a58e60); }
    [Rva(0x6a58e20)] public static BitArray256 operator &(BitArray256 a, BitArray256 b) { throw new NoImpl(0x6a58e20); }
    [Rva(0x6a58ea0)] public static bool operator ==(BitArray256 a, BitArray256 b) { throw new NoImpl(0x6a58ea0); }
    [Rva(0x6a58ee0)] public static bool operator !=(BitArray256 a, BitArray256 b) { throw new NoImpl(0x6a58ee0); }
    [Rva(0x6a582c0)] public override bool Equals(object obj) { throw new NoImpl(0x6a582c0); }
    [Rva(0x6a58480)] public override int GetHashCode() { throw new NoImpl(0x6a58480); }
    [Rva(0x6a58400)] public bool GetBool(byte index) { ulong word=index<64?data1:index<128?data2:index<192?data3:data4; return (word&(1UL<<index))!=0; }
    [Rva(0x6a58540)] public void SetBool(uint index, bool value) { ulong mask=1UL<<(int)index; if(index<64) data1=value?data1|mask:data1&~mask; else if(index<128) data2=value?data2|mask:data2&~mask; else if(index<192)data3=value?data3|mask:data3&~mask; else data4=value?data4|mask:data4&~mask; }
    [Rva(0x6a58520)] public void SetAllTrue() { throw new NoImpl(0x6a58520); }
    [Rva(0x6a58500)] public void SetAllFalse() { throw new NoImpl(0x6a58500); }
    [Rva(0x6a58290)] public static BitArray256 AllTrue() { throw new NoImpl(0x6a58290); }
    [Rva(0x6a58290)] public static BitArray256 AllFalse() { throw new NoImpl(0x6a58290); }
    [Rva(0x6a58440)] public Enumerator GetEnumerator() { throw new NoImpl(0x6a58440); }
    [Rva(0x6a586a0)] public static int _TrailingZeroCount(ulong value) { ulong single=unchecked(0UL-value)&value; return s_deBruijnTrailingZero64[unchecked(single*DEBRUIJN64)>>58]; }
    [Rva(0x6a585d0)] public static int TrailingZeroCount(ulong value) { return _TrailingZeroCount(value); }
    static BitArray256() { } // .cctor 0x6a58740: static data is imported from original memory

    public partial struct Enumerator
    {
        public ulong m_w0;
        public ulong m_w1;
        public ulong m_w2;
        public ulong m_w3;
        public int m_limbIndex;
        public byte m_current;

        public byte Current
        {
            [Rva(0x52cd10)] get { throw new NoImpl(0x52cd10); }
        }
        [Rva(0x6a741a0)] public Enumerator(BitArray256 source) : this() { throw new NoImpl(0x6a741a0); }
        [Rva(0x6a74080)] public bool MoveNext() { throw new NoImpl(0x6a74080); }
    }
}
