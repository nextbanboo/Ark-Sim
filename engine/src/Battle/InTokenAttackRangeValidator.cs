using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class InTokenAttackRangeValidator : TargetValidator
{
    [Rva(0xad3a30)] public override bool Validate(Entity target) { if(!base.Validate(target))return false;using(var list=BattleController.AllocateEntityList_DISPOSE()){if(owner is Character c)c.FetchTokenOrHost(int.MaxValue,list,null);if((list?.Count??0)==0)return false;foreach(var e in list){var tiles=(e as Unit)?.attackRangeTiles;if((tiles?.Count??0)!=0&&tiles.Contains(target.rootTile))return true;}return false;} }
    [Rva(0xad3e60)] public InTokenAttackRangeValidator() { throw new NoImpl(0xad3e60); }
}
