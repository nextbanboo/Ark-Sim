using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening;

public delegate float EaseFunction(float time, float duration, float overshootOrAmplitude, float period);
