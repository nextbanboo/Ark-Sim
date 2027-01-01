using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MultiTargetValidator : TargetValidator
{
    public bool _isAnd;
    public TargetValidator[] _validators;
    public TargetValidator[] _invertedValidators;

    [Rva(0xad61a0)] public override void SetData(Entity owner, Blackboard blackboard, bool ignoreTargetSide) { base.SetData(owner,blackboard,ignoreTargetSide);for(int i=0;i<(_validators?.Length??0);i++)_validators[i].SetData(owner,blackboard,ignoreTargetSide);for(int i=0;i<(_invertedValidators?.Length??0);i++)_invertedValidators[i].SetData(owner,blackboard,ignoreTargetSide); }
    [Rva(0xad63d0)] public override bool Validate(Entity target) { bool r=_isAnd;for(int i=0;i<(_validators?.Length??0);i++){bool v=_validators[i].Validate(target);r=_isAnd?r&v:r|v;}for(int i=0;i<(_invertedValidators?.Length??0);i++){bool v=!_invertedValidators[i].Validate(target);r=_isAnd?r&v:r|v;}return r; }
    [Rva(0xad65c0)] public MultiTargetValidator() { throw new NoImpl(0xad65c0); }
}
