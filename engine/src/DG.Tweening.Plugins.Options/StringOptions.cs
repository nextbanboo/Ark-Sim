using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Options;

public partial struct StringOptions : IPlugOptions
{
    public bool richTextEnabled;
    public ScrambleMode scrambleMode;
    public char[] scrambledChars;
    public int startValueStrippedLength;
    public int changeValueStrippedLength;

    [Rva(0x451cb80)] public void Reset() { throw new NoImpl(0x451cb80); }
}
