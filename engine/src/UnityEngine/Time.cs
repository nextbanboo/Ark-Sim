using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Time
{
    public static float time
    {
        [Rva(0x6ee5030)] get { return _time; }
    }
    public static double timeAsDouble
    {
        [Rva(0x6ee4f70)] get { throw new NoImpl(0x6ee4f70); }
    }
    public static float timeSinceLevelLoad
    {
        [Rva(0x6ee5000)] get { throw new NoImpl(0x6ee5000); }
    }
    public static double timeSinceLevelLoadAsDouble
    {
        [Rva(0x6ee4fd0)] get { throw new NoImpl(0x6ee4fd0); }
    }
    public static float deltaTime
    {
        [Rva(0x6ee4ca0)] get { return _dt; }
    }
    public static float fixedTime
    {
        [Rva(0x6ee4d30)] get { return _ftime; }
    }
    public static double fixedTimeAsDouble
    {
        [Rva(0x6ee4d00)] get { throw new NoImpl(0x6ee4d00); }
    }
    public static float unscaledTime
    {
        [Rva(0x6ee50c0)] get { return _time; }
    }
    public static double unscaledTimeAsDouble
    {
        [Rva(0x6ee5090)] get { throw new NoImpl(0x6ee5090); }
    }
    public static float fixedUnscaledTime
    {
        [Rva(0x6ee4dc0)] get { throw new NoImpl(0x6ee4dc0); }
    }
    public static double fixedUnscaledTimeAsDouble
    {
        [Rva(0x6ee4d90)] get { throw new NoImpl(0x6ee4d90); }
    }
    public static float unscaledDeltaTime
    {
        [Rva(0x6ee5060)] get { return _dt; }
    }
    public static float fixedUnscaledDeltaTime
    {
        [Rva(0x6ee4d60)] get { throw new NoImpl(0x6ee4d60); }
    }
    public static float fixedDeltaTime
    {
        [Rva(0x6ee4cd0)] get { return _fdt; }
        [Rva(0x6ee5190)] set { throw new NoImpl(0x6ee5190); }
    }
    public static float maximumDeltaTime
    {
        [Rva(0x6ee4e50)] get { return 1f / 3f; }
        [Rva(0x6ee51d0)] set { throw new NoImpl(0x6ee51d0); }
    }
    public static float smoothDeltaTime
    {
        [Rva(0x6ee4f40)] get { return _dt; }
    }
    public static float maximumParticleDeltaTime
    {
        [Rva(0x6ee4e80)] get { throw new NoImpl(0x6ee4e80); }
        [Rva(0x6ee5210)] set { throw new NoImpl(0x6ee5210); }
    }
    public static float timeScale
    {
        [Rva(0x6ee4fa0)] get { return _scale; }
        [Rva(0x6ee5250)] set { _scale = value; }
    }
    public static int frameCount
    {
        [Rva(0x6ee4df0)] get { return _frame; }
    }
    public static int renderedFrameCount
    {
        [Rva(0x6ee4f10)] get { throw new NoImpl(0x6ee4f10); }
    }
    public static float realtimeSinceStartup
    {
        [Rva(0x6ee4ee0)] get { return _time; }
    }
    public static double realtimeSinceStartupAsDouble
    {
        [Rva(0x6ee4eb0)] get { return _time; }
    }
    public static float captureDeltaTime
    {
        [Rva(0x6ee4b20)] get { throw new NoImpl(0x6ee4b20); }
        [Rva(0x6ee50f0)] set { throw new NoImpl(0x6ee50f0); }
    }
    public static int captureFramerate
    {
        [Rva(0x6ee4b50)] get { throw new NoImpl(0x6ee4b50); }
        [Rva(0x6ee5130)] set { throw new NoImpl(0x6ee5130); }
    }
    public static bool inFixedTimeStep
    {
        [Rva(0x6ee4e20)] get { throw new NoImpl(0x6ee4e20); }
    }
    [Rva(0x52acc0)] public Time() { }
}
