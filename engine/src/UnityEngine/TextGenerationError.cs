using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public enum TextGenerationError
{
    None = 0,
    CustomSizeOnNonDynamicFont = 1,
    CustomStyleOnNonDynamicFont = 2,
    NoFont = 4,
}
