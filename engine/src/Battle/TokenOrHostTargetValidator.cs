using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TokenOrHostTargetValidator : TargetValidator
{
    public bool _isTargetEnemy;
    public bool _isOwnerEnemy;
    public bool _checkIsSameHost;

    [Rva(0xadd410)] public override bool Validate(Entity target) { if(_isTargetEnemy)return BattleUtil.CheckTokenAndHostRelationship(target as Enemy,owner as Unit);if(_isOwnerEnemy)return BattleUtil.CheckTokenAndHostRelationship(target as Character,owner as Enemy);if(_checkIsSameHost)return BattleUtil.CheckTokenWithSameHostRelationship(target as Character,owner as Character);return BattleUtil.CheckTokenAndHostRelationship(target as Character,owner as Character); }
    [Rva(0xadd810)] public TokenOrHostTargetValidator() { throw new NoImpl(0xadd810); }
}
