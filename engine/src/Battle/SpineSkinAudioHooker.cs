using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SpineSkinAudioHooker : MonoBehaviour
{
    public ReplacePair[] _replaceAudioPairs;

    public IEnumerable<ReplacePair> replaceAudioPairs
    {
        [Rva(0x9f0dd0)] get { return _replaceAudioPairs; }
    }
    [Rva(0x9f0ae0)] public bool TryHookAudio(string signal, string subSingal, string skin, out string newSignal, out string newSubSignal) { throw new NoImpl(0x9f0ae0); }
    [Rva(0x9f0d40)] public SpineSkinAudioHooker() { throw new NoImpl(0x9f0d40); }

    public partial struct ReplacePair
    {
        public string targetSkin;
        public string fromSignal;
        public string fromSubsignal;
        public string toSignal;
        public string toSubSignal;

    }
}
