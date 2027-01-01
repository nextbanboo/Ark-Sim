using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TokenOrHostSelector : TargetSelector
{
    public int _maxTargetNum;
    public bool _checkBuff;
    public string _buffKey;
    public bool _isExcluded;

    public bool checkBuff
    {
        [Rva(0xaafbe0)] get { return _checkBuff; }
    }
    public Character character { get; set; }
    public int maxTargetNum
    {
        [Rva(0xaafc40)] get { throw new NoImpl(0xaafc40); }
    }
    [Rva(0xaaf9b0)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator);character=owner as Character; }
    [Rva(0xaaf6b0)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { throw new NoImpl(0xaaf6b0); }
    [Rva(0xaaf940)] public override List<Tile> FindTiles(Vector2 pos) { return null; }
    [Rva(0xaaf570)] public override bool CheckTargetIn(ILocatable target) { throw new NoImpl(0xaaf570); }
    [Rva(0xaafb10)] public TokenOrHostSelector() { throw new NoImpl(0xaafb10); }
}
