using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public abstract partial class KeyFrames<TInput, TOutput> : List<KeyFrames<TInput, TOutput>.KeyFrame> where TInput : TOutput
{
    public int frameCnt
    {
        get { throw new NoImpl(0x0); }
    }
    public int minLevel
    {
        get { throw new NoImpl(0x0); }
    }
    public int maxLevel
    {
        get { throw new NoImpl(0x0); }
    }
    public bool CheckRange(int level) { throw new NoImpl(0x0); }
    public bool TryGetData(int level, out TOutput data) { throw new NoImpl(0x0); }
    public abstract TOutput LerpData(KeyFrames<TInput, TOutput>.KeyFrame from, KeyFrames<TInput, TOutput>.KeyFrame to, int level);
    public KeyFrames() { throw new NoImpl(0x0); }

    public partial class KeyFrame
    {
        public int level;
        public TInput data;

        public KeyFrame() { throw new NoImpl(0x0); }
    }
}
