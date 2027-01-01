using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface ICharWordData
{
    string GetWordKey();
    string GetCharId();
    string GetVoiceId();
    string GetVoiceAsset();
}
