using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core.Easing;

public static partial class EaseManager
{
    public const float _PiOver2 = 1.57079637f;
    public const float _TwoPi = 6.28318548f;

    [Rva(0x4523a60)] public static float Evaluate(Tween t, float time, float duration, float overshootOrAmplitude, float period) { return Evaluate(t.easeType, t.customEase, time, duration, overshootOrAmplitude, period); }
    [Rva(0x4522cd0)] public static float Evaluate(Ease easeType, EaseFunction customEase, float time, float duration, float overshootOrAmplitude, float period)
    {
        float u;
        switch (easeType)
        {
            case Ease.Linear:
                return time / duration;
            case Ease.InSine:
                return -(float)Math.Cos(time / duration * _PiOver2) + 1f;
            case Ease.OutSine:
                return (float)Math.Sin(time / duration * _PiOver2);
            case Ease.InOutSine:
                return -0.5f * ((float)Math.Cos(3.14159274f * time / duration) - 1f);
            case Ease.InQuad:
                u = time / duration;
                return u * u;
            case Ease.InOutQuad:
                u = time / (duration * 0.5f);
                if (u < 1f) return 0.5f * u * u;
                u -= 1f;
                return -0.5f * (u * (u - 2f) - 1f);
            case Ease.InCubic:
                u = time / duration;
                return u * u * u;
            case Ease.OutCubic:
                u = time / duration - 1f;
                return u * u * u + 1f;
            case Ease.InOutCubic:
                u = time / (duration * 0.5f);
                if (u < 1f) return 0.5f * u * u * u;
                u -= 2f;
                return 0.5f * (u * u * u + 2f);
            case Ease.InQuart:
                u = time / duration;
                return u * u * u * u;
            case Ease.OutQuart:
                u = time / duration - 1f;
                return -(u * u * u * u - 1f);
            case Ease.InOutQuart:
                u = time / (duration * 0.5f);
                if (u < 1f) return 0.5f * u * u * u * u;
                u -= 2f;
                return -0.5f * (u * u * u * u - 2f);
            case Ease.InQuint:
                u = time / duration;
                return u * u * u * u * u;
            case Ease.OutQuint:
                u = time / duration - 1f;
                return u * u * u * u * u + 1f;
            case Ease.InOutQuint:
                u = time / (duration * 0.5f);
                if (u < 1f) return 0.5f * u * u * u * u * u;
                u -= 2f;
                return 0.5f * (u * u * u * u * u + 2f);
            case Ease.InExpo:
                if (time == 0f) return 0f;
                return (float)Math.Pow(2.0, 10f * (time / duration - 1f));
            case Ease.OutExpo:
                if (time == duration) return 1f;
                return -(float)Math.Pow(2.0, -10f * time / duration) + 1f;
            case Ease.InOutExpo:
                if (time == 0f) return 0f;
                if (time == duration) return 1f;
                u = time / (duration * 0.5f);
                if (u < 1f) return 0.5f * (float)Math.Pow(2.0, 10f * (u - 1f));
                return 0.5f * (-(float)Math.Pow(2.0, -10f * (u - 1f)) + 2f);
            case Ease.InCirc:
                u = time / duration;
                return -((float)Math.Sqrt(1f - u * u) - 1f);
            case Ease.OutCirc:
                u = time / duration - 1f;
                return (float)Math.Sqrt(1f - u * u);
            case Ease.InOutCirc:
                u = time / (duration * 0.5f);
                if (u < 1f) return -0.5f * ((float)Math.Sqrt(1f - u * u) - 1f);
                u -= 2f;
                return 0.5f * ((float)Math.Sqrt(1f - u * u) + 1f);
            case Ease.InElastic:
            case Ease.OutElastic:
            case Ease.InOutElastic:
            {
                if (time == 0f) return 0f;
                bool both = easeType == Ease.InOutElastic;
                u = time / (both ? duration * 0.5f : duration);
                if (u == (both ? 2f : 1f)) return 1f;
                if (period == 0f) period = duration * (both ? 0.450000018f : 0.3f);
                float phase;
                if (overshootOrAmplitude < 1f)
                {
                    overshootOrAmplitude = 1f;
                    phase = period * 0.25f;
                }
                else phase = period / _TwoPi * (float)Math.Asin(1f / overshootOrAmplitude);
                bool inward = easeType == Ease.InElastic || (both && u < 1f);
                if (easeType != Ease.OutElastic) u -= 1f;
                float wave = overshootOrAmplitude * (float)Math.Pow(2.0, (inward ? 10f : -10f) * u)
                    * (float)Math.Sin((u * duration - phase) * _TwoPi / period);
                if (inward) return both ? wave * -0.5f : -wave;
                return (both ? wave * 0.5f : wave) + 1f;
            }
            case Ease.InBack:
                u = time / duration;
                return u * u * ((overshootOrAmplitude + 1f) * u - overshootOrAmplitude);
            case Ease.OutBack:
                u = time / duration - 1f;
                return u * u * ((overshootOrAmplitude + 1f) * u + overshootOrAmplitude) + 1f;
            case Ease.InOutBack:
                overshootOrAmplitude *= 1.525f;
                u = time / (duration * 0.5f);
                if (u < 1f) return 0.5f * (u * u * ((overshootOrAmplitude + 1f) * u - overshootOrAmplitude));
                u -= 2f;
                return 0.5f * (u * u * ((overshootOrAmplitude + 1f) * u + overshootOrAmplitude) + 2f);
            // The three Bounce branches share the piecewise polynomial of 0x4521fd0.
            case Ease.InBounce:
            case Ease.OutBounce:
            case Ease.InOutBounce:
            {
                bool both = easeType == Ease.InOutBounce;
                bool inward = easeType == Ease.InBounce || (both && time < duration * 0.5f);
                if (both)
                {
                    time += time;
                    if (!inward) time -= duration;
                }
                u = (inward ? duration - time : time) / duration;
                float bounce;
                if (u < 0.363636374f) bounce = 7.5625f * u * u;
                else if (u < 0.727272749f)
                {
                    u -= 0.545454562f;
                    bounce = 7.5625f * u * u + 0.75f;
                }
                else if (u < 0.909090936f)
                {
                    u -= 0.818181813f;
                    bounce = 7.5625f * u * u + 0.9375f;
                }
                else
                {
                    u -= 0.954545438f;
                    bounce = 7.5625f * u * u + 0.984375f;
                }
                if (inward) bounce = 1f - bounce;
                if (!both) return bounce;
                return inward ? bounce * 0.5f : bounce * 0.5f + 0.5f;
            }
            case Ease.Flash:
            case Ease.InFlash:
            case Ease.OutFlash:
            case Ease.InOutFlash:
            {
                int step = (int)Math.Ceiling(time / duration * overshootOrAmplitude);
                float stepDuration = duration / overshootOrAmplitude;
                time -= stepDuration * (step - 1);
                int direction = (step & 1) * 2 - 1;
                if (direction < 0) time -= stepDuration;
                u = direction * time / (easeType == Ease.InOutFlash ? stepDuration * 0.5f : stepDuration);
                float value;
                if (easeType == Ease.InFlash) value = u * u;
                else if (easeType == Ease.OutFlash) value = -u * (u - 2f);
                else if (easeType == Ease.InOutFlash)
                {
                    if (u < 1f) value = u * 0.5f * u;
                    else
                    {
                        u -= 1f;
                        value = -0.5f * ((u - 2f) * u - 1f);
                    }
                }
                else value = u;

                // Flash.WeightedEase (0x4525a30) uses the parity of the truncated amplitude.
                bool even = ((int)overshootOrAmplitude & 1) == 0;
                if ((direction > 0 && even) || (direction < 0 && !even)) ++step;
                float weighted = 0f, offset = 0f;
                if (period > 0f)
                {
                    float truncated = (float)Math.Truncate(overshootOrAmplitude);
                    float fraction = overshootOrAmplitude - truncated;
                    if (truncated % 2f > 0f) fraction = 1f - fraction;
                    offset = step * fraction / overshootOrAmplitude;
                    weighted = (overshootOrAmplitude - step) * value / overshootOrAmplitude;
                }
                else if (period < 0f)
                {
                    period = -period;
                    weighted = step * value / overshootOrAmplitude;
                }
                float result = (weighted - value) * period + offset + value;
                return result > 1f ? 1f : result;
            }
            case Ease.INTERNAL_Zero:
                return 1f;
            case Ease.INTERNAL_Custom:
                return customEase(time, duration, overshootOrAmplitude, period);
            case Ease.OutQuad:
            default:
                u = time / duration;
                return -u * (u - 2f);
        }
    }
    [Rva(0x4523ac0)] public static EaseFunction ToEaseFunction(Ease ease) { throw new NoImpl(0x4523ac0); }
    [Rva(0x4523ab0)] public static bool IsFlashEase(Ease ease) { return unchecked((uint)((int)ease-32))<=3u; }
}
