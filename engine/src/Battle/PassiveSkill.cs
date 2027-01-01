using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class PassiveSkill : BasicSkill
{
    public bool _attachInDummy;

    [Rva(0x9ed280)] public override void OnInit() { base.OnInit();bool dummy=owner!=null&&(owner as Unit).isDummy;if(!ability.isAttached&&(_attachInDummy||!dummy))ability.Attach(owner); }
    [Rva(0x9ed1f0)] public override bool DoCast(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide) { return false; }
    [Rva(0x9ed3b0)] public override bool UseSkill(PlayerSide operationSide) { return false; }
    [Rva(0x9ed420)] public PassiveSkill() { throw new NoImpl(0x9ed420); }
}
