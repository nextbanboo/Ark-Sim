using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerGallery
{
    public bool firstRewards;
    public Dictionary<string, PlayerArtMagazineLeafData> leafMap;
    public List<string> magazineSquad;
    public Dictionary<string, bool> collectionRewards;
    public Dictionary<string, long> stickerMap;
    public Dictionary<string, Dictionary<string, int>> offlineList;

    [Rva(0x52acc0)] public PlayerGallery() { }
}
