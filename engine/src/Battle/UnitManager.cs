using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class UnitManager
{
    public ListDict<PlayerSide, int> m_activePlayerCharacterCnt;

    public UnorderedArray<Unit> allUnits { get; set; }
    public UnorderedArray<Unit> characters { get; set; }
    public UnorderedArray<Unit> enemies { get; set; }
    public UnorderedArray<Unit> neutralUnits { get; set; }
    public UnorderedArray<Unit> typEnemies { get; set; }
    public UnorderedArray<Unit> typCharacters { get; set; }
    public int enemyCnt
    {
        [Rva(0xb3ec80)] get { return enemies.count; }
    }
    public int characterCnt
    {
        [Rva(0xb3ec40)] get { throw new NoImpl(0xb3ec40); }
    }
    public int neutralCnt
    {
        [Rva(0xb3ecc0)] get { throw new NoImpl(0xb3ecc0); }
    }
    [Rva(0xb3dc90)] public int GetPlayerCharacterCnt(PlayerSide playerSide) { if(playerSide==0) playerSide=BattleController.instance.playerSide; return m_activePlayerCharacterCnt[playerSide]; }
    [Rva(0xb3e370)] public void SetPlayerCharacterCnt(int delta, PlayerSide side) { if(side==0) side=BattleController.instance.playerSide; m_activePlayerCharacterCnt.TryGetValue(side,out var value); m_activePlayerCharacterCnt[side]=value+delta; }
    [Rva(0xb3e9d0)] public UnitManager(int capacity, List<PlayerSide> activePlayers) { throw new NoImpl(0xb3e9d0); }
    [Rva(0xb3e130)] public void Register(Unit unit) { allUnits.Add(unit); switch(unit.side){case SideType.ALLY: characters.Add(unit); if(unit is Character c) SetPlayerCharacterCnt(c.remainingCharacterCntVolume,unit.playerSide); break; case SideType.ENEMY: enemies.Add(unit); break; case SideType.NEUTRAL: neutralUnits.Add(unit); break;} if(unit is Enemy) typEnemies.Add(unit); else if(unit is Character) typCharacters.Add(unit); }
    [Rva(0xb3e7c0)] public void Unregister(Unit unit) { allUnits.Remove(unit); switch(unit.side){case SideType.ALLY: if(characters.Remove(unit) && unit is Character c) SetPlayerCharacterCnt(-c.remainingCharacterCntVolume,unit.playerSide); break; case SideType.ENEMY: enemies.Remove(unit); break; case SideType.NEUTRAL: neutralUnits.Remove(unit); break;} if(unit is Enemy) typEnemies.Remove(unit); else if(unit is Character) typCharacters.Remove(unit); }
    [Rva(0xb3dd30)] public UnorderedArray<Unit> GetUnitsBySingleSide(SideType sidePower2) { switch((int)sidePower2){case 1:return characters;case 2:return enemies;case 4:return neutralUnits;}DLog.LogError(string.Format("SideType is not single! sideType is {0}",sidePower2.ToString()));var a=new UnorderedArray<Unit>(512);if(((int)sidePower2&1)!=0)foreach(var item in characters)a.Add(item);if(((int)sidePower2&2)!=0)foreach(var item in enemies)a.Add(item);if(((int)sidePower2&4)!=0)foreach(var item in neutralUnits)a.Add(item);return a; }
    [Rva(0xb3d190)] public Character GetCharacterById(string id) { throw new NoImpl(0xb3d190); }
    [Rva(0xb3da40)] public Character GetFirstCharacterByUid(uint uniqueId) { for(int i=0;i<characters.count;i++){var c=characters[i] as Character; if(c!=null && c.data.uniqueId==uniqueId) return c;} return null; }
    [Rva(0xb3d8e0)] public Character GetFirstCharacterByInstanceUid(uint instanceUid) { throw new NoImpl(0xb3d8e0); }
    [Rva(0xb3dbb0)] public Unit GetFirstEnemyByInstanceUid(uint instanceUid) { throw new NoImpl(0xb3dbb0); }
    [Rva(0xb3d310)] public ReusableList<Entity> GetCharactersByCardUid_DISPOSE(uint cardUid) { throw new NoImpl(0xb3d310); }
    [Rva(0xb3d4c0)] public ReusableList<Entity> GetCharactersById_DISPOSE(string id, SideType sideType) { throw new NoImpl(0xb3d4c0); }
    [Rva(0xb3d010)] public Character GetCharacterByAlias(string alias) { throw new NoImpl(0xb3d010); }
    [Rva(0xb3e440)] public bool TryGetCharacterById(string id, out Character character) { throw new NoImpl(0xb3e440); }
    [Rva(0xb3e600)] public bool TryGetCharacterByUid(uint uniqueId, out Character character) { throw new NoImpl(0xb3e600); }
    protected UnitManager() { } // Placeholder: for subclasses and for loading snapshots
}
