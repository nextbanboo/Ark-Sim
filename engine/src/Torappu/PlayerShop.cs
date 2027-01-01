using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerShop
{
    public PlayerLowQCShopProgressData lowQCShop;
    public PlayerHighQCShopProgressData highQCShop;
    public PlayerClassicQCShopProgressData classicQCShop;
    public PlayerCommonShopProgressData extraQCShop;
    public PlayerLMTGSProgressData lmtgsQCShop;
    public PlayerEPGSProgressData epgsQCShop;
    public PlayerEPGSProgressData repQCShop;
    public PlayerCashProgressData cashShop;
    public PlayerGiftProgressData giftShop;
    public PlayerSocialShopData socialShop;
    public PlayerFurnitureShopData furnitureShop;
    public PlayerSkinShopData skinShop;

    [Rva(0x225ee90)] public PlayerShop() { throw new NoImpl(0x225ee90); }
}
