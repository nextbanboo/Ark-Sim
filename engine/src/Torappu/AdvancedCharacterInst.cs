using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AdvancedCharacterInst : CharacterInst
{
    public CharacterData.UniqueEquipPair[] uniEquipIds;
    public bool showSpIllust;
    public CharacterData.MasterInfo[] masterInfos;

    [Rva(0x2463680)] public AdvancedCharacterInst() { }
    [Rva(0x2463690)] public AdvancedCharacterInst(PlayerCharacter player) { throw new NoImpl(0x2463690); }
    [Rva(0x2463860)] public AdvancedCharacterInst(CharQuery query, int level, EvolvePhase phase, int potential, List<CharacterData.UniqueEquipPair> pair) { throw new NoImpl(0x2463860); }
    public override void DuplicateRef<T>(ref T newInst) { throw new NoImpl(0x0); }
}
