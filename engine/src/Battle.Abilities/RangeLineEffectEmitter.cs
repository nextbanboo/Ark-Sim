using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class RangeLineEffectEmitter : AbstractEffectEmitter, BattleAttackRangeController.IRangeListener
{
    public string _edgeLineRendererEffectKey;
    public string _disableBlackboardKey;
    public float _heightOffset;
    public bool _onlyUpdateOnceOnAttach;
    public Vector3 _lineOffsetToMapCenter;
    public List<GridPosition> m_curAttackRange;
    public RangeLineEffectHandler m_handler;

    [Rva(0x108cfe0)] [Visual] public override void GatherEffects(List<string> effects) { }
    [Rva(0x108d460)] [Visual] public override void SetData(Blackboard blackboard) { base.SetData(blackboard); }
    [Rva(0x108d180)] [Visual] public override void OnEvent(AbilityStandard.Event ev) { }
    [Rva(0x108d3d0)] [Visual] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime); }
    [Rva(0x108d080)] [Visual] public void OnCharacterAttackRangeUpdate(Character character, Dictionary<Character, List<Tile>> allRangeTiles) { }
    [Rva(0x108d710)] [Visual] public void _DoUpdateRange(Character character, Dictionary<Character, List<Tile>> allRangeTiles) { }
    [Rva(0x108db80)] [Visual] public void _OnAttached() { }
    [Rva(0x108dd00)] [Visual] public void _OnDetached() { }
    [Rva(0x108d120)] [Visual] public void OnDestroy() { }
    [Rva(0x108dd80)] [Visual] public RangeLineEffectEmitter() { }

    public sealed partial class __c
    {
        public static __c __9;
        public static Converter<Tile, GridPosition> __9__12_0;

        static __c() { } // .cctor 0x10913d0: static data is imported from original memory
        [Rva(0x52acc0)] [Visual] public __c() { }
        [Rva(0xfb5d60)] [Visual] public GridPosition __DoUpdateRange_b__12_0(Tile tile) { return default; }
    }
}
