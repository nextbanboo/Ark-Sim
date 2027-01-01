using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.UI;

public partial interface IPlayerStatus
{
    AvatarInfo GetAvatarInfo();
    string GetSecretarySkinId();
    bool GetSecretarySkinSp();
}
