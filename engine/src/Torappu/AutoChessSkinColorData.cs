using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AutoChessSkinColorData
{
    public string autochessSkinId;
    public string garrisonIconColor1;
    public string garrisonIconColor2;
    public string garrisonIconColor3;
    public string bondColor;
    public string bondIconColor;
    public string chessNameColor;
    public string saleColor1;
    public string saleColor2;
    public string destroyColor1;
    public string destroyColor2;
    public string countdownHintColor;
    public string obIconColor;
    public string skinDarkColor;
    public string skinLightColor;

    [Rva(0x52acc0)] public AutoChessSkinColorData() { }
}
