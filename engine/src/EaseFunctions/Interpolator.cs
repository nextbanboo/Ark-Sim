using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EaseFunctions;

public static partial class Interpolator
{
    [Rva(0x69afe90)] public static EasingFunction GetEasingFunction(EaseType easeType)
    {
        switch (easeType)
        {
            case EaseType.unset: return easeInOutQuad;
            case EaseType.easeInQuad: return easeInQuad;
            case EaseType.easeOutQuad: return easeOutQuad;
            case EaseType.easeInOutQuad: return easeInOutQuad;
            case EaseType.easeInCubic: return easeInCubic;
            case EaseType.easeOutCubic: return easeOutCubic;
            case EaseType.easeInOutCubic: return easeInOutCubic;
            case EaseType.easeInQuart: return easeInQuart;
            case EaseType.easeOutQuart: return easeOutQuart;
            case EaseType.easeInOutQuart: return easeInOutQuart;
            case EaseType.easeInQuint: return easeInQuint;
            case EaseType.easeOutQuint: return easeOutQuint;
            case EaseType.easeInOutQuint: return easeInOutQuint;
            case EaseType.easeOutInQuint: return easeOutInQuint;
            case EaseType.easeInSine: return easeInSine;
            case EaseType.easeOutSine: return easeOutSine;
            case EaseType.easeInOutSine: return easeInOutSine;
            case EaseType.easeInExpo: return easeInExpo;
            case EaseType.easeOutExpo: return easeOutExpo;
            case EaseType.easeInOutExpo: return easeInOutExpo;
            case EaseType.easeInCirc: return easeInCirc;
            case EaseType.easeOutCirc: return easeOutCirc;
            case EaseType.easeInOutCirc: return easeInOutCirc;
            case EaseType.linear: return linear;
            case EaseType.spring: return spring;
            case EaseType.easeInBounce: return easeInBounce;
            case EaseType.easeOutBounce: return easeOutBounce;
            case EaseType.easeInOutBounce: return easeInOutBounce;
            case EaseType.easeInBack: return easeInBack;
            case EaseType.easeOutBack: return easeOutBack;
            case EaseType.easeInOutBack: return easeInOutBack;
            case EaseType.easeInElastic: return easeInElastic;
            case EaseType.easeOutElastic: return easeOutElastic;
            case EaseType.easeInOutElastic: return easeInOutElastic;
            default: return linear;
        }
    }
    [Rva(0x69b05f0)] public static float GetEasingValue(float start, float end, float value, EaseType easeType) { throw new NoImpl(0x69b05f0); }
    [Rva(0x69b13f0)] public static float linear(float start, float end, float value) { throw new NoImpl(0x69b13f0); }
    [Rva(0x69b0660)] public static float clerp(float start, float end, float value) { throw new NoImpl(0x69b0660); }
    [Rva(0x69b14d0)] public static float spring(float start, float end, float value) { throw new NoImpl(0x69b14d0); }
    [Rva(0x69b0f00)] public static float easeInQuad(float start, float end, float value) { throw new NoImpl(0x69b0f00); }
    [Rva(0x69b1300)] public static float easeOutQuad(float start, float end, float value) { return -(end - start) * value * (value - 2f) + start; }
    [Rva(0x69b0d60)] public static float easeInOutQuad(float start, float end, float value) { throw new NoImpl(0x69b0d60); }
    [Rva(0x69b0800)] public static float easeInCubic(float start, float end, float value) { throw new NoImpl(0x69b0800); }
    [Rva(0x69b1120)] public static float easeOutCubic(float start, float end, float value) { throw new NoImpl(0x69b1120); }
    [Rva(0x69b0b40)] public static float easeInOutCubic(float start, float end, float value) { throw new NoImpl(0x69b0b40); }
    [Rva(0x69b0f20)] public static float easeInQuart(float start, float end, float value) { throw new NoImpl(0x69b0f20); }
    [Rva(0x69b1330)] public static float easeOutQuart(float start, float end, float value) { throw new NoImpl(0x69b1330); }
    [Rva(0x69b0dc0)] public static float easeInOutQuart(float start, float end, float value) { throw new NoImpl(0x69b0dc0); }
    [Rva(0x69b0f40)] public static float easeInQuint(float start, float end, float value) { throw new NoImpl(0x69b0f40); }
    [Rva(0x69b1270)] public static float easeOutInQuint(float start, float end, float value) { throw new NoImpl(0x69b1270); }
    [Rva(0x69b1370)] public static float easeOutQuint(float start, float end, float value) { throw new NoImpl(0x69b1370); }
    [Rva(0x69b0e30)] public static float easeInOutQuint(float start, float end, float value) { throw new NoImpl(0x69b0e30); }
    [Rva(0x69b0f60)] public static float easeInSine(float start, float end, float value) { throw new NoImpl(0x69b0f60); }
    [Rva(0x69b13b0)] public static float easeOutSine(float start, float end, float value) { throw new NoImpl(0x69b13b0); }
    [Rva(0x69b0ea0)] public static float easeInOutSine(float start, float end, float value) { throw new NoImpl(0x69b0ea0); }
    [Rva(0x69b08f0)] public static float easeInExpo(float start, float end, float value) { throw new NoImpl(0x69b08f0); }
    [Rva(0x69b1210)] public static float easeOutExpo(float start, float end, float value) { throw new NoImpl(0x69b1210); }
    [Rva(0x69b0cd0)] public static float easeInOutExpo(float start, float end, float value) { throw new NoImpl(0x69b0cd0); }
    [Rva(0x69b0790)] public static float easeInCirc(float start, float end, float value) { throw new NoImpl(0x69b0790); }
    [Rva(0x69b10c0)] public static float easeOutCirc(float start, float end, float value) { throw new NoImpl(0x69b10c0); }
    [Rva(0x69b0a80)] public static float easeInOutCirc(float start, float end, float value) { throw new NoImpl(0x69b0a80); }
    [Rva(0x69b0740)] public static float easeInBounce(float start, float end, float value) { throw new NoImpl(0x69b0740); }
    [Rva(0x69b0ff0)] public static float easeOutBounce(float start, float end, float value) { throw new NoImpl(0x69b0ff0); }
    [Rva(0x69b09c0)] public static float easeInOutBounce(float start, float end, float value) { throw new NoImpl(0x69b09c0); }
    [Rva(0x69b0710)] public static float easeInBack(float start, float end, float value) { throw new NoImpl(0x69b0710); }
    [Rva(0x69b0fb0)] public static float easeOutBack(float start, float end, float value) { throw new NoImpl(0x69b0fb0); }
    [Rva(0x69b0940)] public static float easeInOutBack(float start, float end, float value) { throw new NoImpl(0x69b0940); }
    [Rva(0x69b1430)] public static float punch(float amplitude, float value) { throw new NoImpl(0x69b1430); }
    [Rva(0x69b0820)] public static float easeInElastic(float start, float end, float value) { throw new NoImpl(0x69b0820); }
    [Rva(0x69b1150)] public static float easeOutElastic(float start, float end, float value) { throw new NoImpl(0x69b1150); }
    [Rva(0x69b0ba0)] public static float easeInOutElastic(float start, float end, float value) { throw new NoImpl(0x69b0ba0); }

    public enum EaseType
    {
        unset = 0,
        easeInQuad = 1,
        easeOutQuad = 2,
        easeInOutQuad = 3,
        easeInCubic = 4,
        easeOutCubic = 5,
        easeInOutCubic = 6,
        easeInQuart = 7,
        easeOutQuart = 8,
        easeInOutQuart = 9,
        easeInQuint = 10,
        easeOutQuint = 11,
        easeInOutQuint = 12,
        easeOutInQuint = 13,
        easeInSine = 14,
        easeOutSine = 15,
        easeInOutSine = 16,
        easeInExpo = 17,
        easeOutExpo = 18,
        easeInOutExpo = 19,
        easeInCirc = 20,
        easeOutCirc = 21,
        easeInOutCirc = 22,
        linear = 23,
        spring = 24,
        easeInBounce = 25,
        easeOutBounce = 26,
        easeInOutBounce = 27,
        easeInBack = 28,
        easeOutBack = 29,
        easeInOutBack = 30,
        easeInElastic = 31,
        easeOutElastic = 32,
        easeInOutElastic = 33,
        punch = 34,
    }

    public delegate float EasingFunction(float start, float end, float value);
}
