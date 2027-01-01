using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Thorn2ExtraProjectile : SimpleProjectile
{
    public Thorn2CardTalent.Thorn2TileDatas m_tileData;
    public List<ObjectPtr<Projectile>> m_managedProjectiles;
    public ObjectPtr<Character> m_character;
    public uint m_cardUid;
    public List<ObjectPtr<Thorn2PolygonProjectile>> m_links;
    public Tile m_anchorTile;
    public string m_extraRangeId;

    public Tile anchorTile
    {
        [Rva(0x97af40)] get { throw new NoImpl(0x97af40); }
    }
    public bool isCurrent
    {
        [Rva(0x97b060)] get { throw new NoImpl(0x97b060); }
    }
    [Rva(0x979d20)] public void Retire() { throw new NoImpl(0x979d20); }
    [Rva(0x979b30)] public bool RegisterLink(Thorn2PolygonProjectile link) { throw new NoImpl(0x979b30); }
    [Rva(0x979d90)] public void UnregisterLink(Thorn2PolygonProjectile link) { throw new NoImpl(0x979d90); }
    [Rva(0x979410)] public override void OnInit(float initHeight) { throw new NoImpl(0x979410); }
    [Rva(0x979570)] public override void OnProjectileBorn() { throw new NoImpl(0x979570); }
    [Rva(0x979a60)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x979a60); }
    [Rva(0x9793b0)] public override bool ExtraCheckToFinish() { return false; }
    [Rva(0x979940)] public override void OnProjectileStop() { throw new NoImpl(0x979940); }
    [Rva(0x979e70)] public void _ClearCurrent() { throw new NoImpl(0x979e70); }
    [Rva(0x979f50)] public void _SetExtraArea(Tile center, Character character) { throw new NoImpl(0x979f50); }
    [Rva(0x97aba0)] public void _UpdateState() { throw new NoImpl(0x97aba0); }
    [Rva(0x97ae80)] public Thorn2ExtraProjectile() { throw new NoImpl(0x97ae80); }
}
