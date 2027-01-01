using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CharacterAudioHooker : MonoBehaviour
{
    public ReplacePair[] _replaceAudioPairs;

    public IEnumerable<ReplacePair> replaceAudioPairs
    {
        [Rva(0x523c50)] get { throw new NoImpl(0x523c50); }
    }
    [Rva(0x9e43b0)] public bool TryHookAudio(string signal, string subSingal, out string newSignal, out string newSubSignal) { throw new NoImpl(0x9e43b0); }
    [Rva(0x52c1c0)] public CharacterAudioHooker() { }

    public partial struct ReplacePair
    {
        public string fromSignal;
        public string fromSubsignal;
        public string toSignal;
        public string toSubSignal;

    }
}
