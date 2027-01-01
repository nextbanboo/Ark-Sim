using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Torappu.Battle.Action;

namespace Torappu.Battle;

public partial class MapDependentTrap : Trap
{
    public string _defaultSkin;
    public SkinEntry[] _skins;

    [Rva(0xb26fc0)] public override void OnAwake() { base.OnAwake(); _TryLoadSkin(); }
    [Rva(0xb27040)] public bool _CheckNeedToLoadSkin() { return _animator == null; }
    [Rva(0xb270d0)] public bool _TryLoadSkin()
    {
        if (!_CheckNeedToLoadSkin()) return false;
        string key = _defaultSkin;
        if (_skins != null) { var theme = Map.instance.mapTheme; foreach (var s in _skins) if (s.theme == theme) { key = s.skinKey; break; } }
        var skin = BattleController.instance.factory.CreateSkin(SkinType.TRAP, key, null, null);
        if (skin == null) return false;
        skin.transform.parent = transform; skin.transform.SetAsFirstSibling(); Misc.Reset(skin.transform); skin.gameObject.name = "Graphic";
        _animator = skin; return true;
    }
    [Rva(0xb27450)] public MapDependentTrap() { throw new NoImpl(0xb27450); }

    public partial struct SkinEntry
    {
        public string theme;
        public string skinKey;
    }
}
