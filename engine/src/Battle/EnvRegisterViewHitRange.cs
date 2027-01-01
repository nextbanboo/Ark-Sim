using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EnvRegisterViewHitRange : GlobalEnvSystem.EnvEventExecutor
{
    public const string BLOCK_VIEW_TAG = "HIT_RANGE_BLOCK_CHARACTER_VIEW";
    public string _statusView;
    public string _statusNotView;
    public float _tileViewRadius;
    public TargetOptions _selectedSourceOptions;
    public List<string> _specialAllowedTag;
    public List<string> _specialUnviewedBuffKey;
    public ViewHitRangeProvider m_hitRangeProvider;

    [Rva(0x7878b0)] public override void OnPostInit() { throw new NoImpl(0x7878b0); }
    [Rva(0x787760)] public override void OnEnvChanged(string status, Entity target, Entity sourceNullable) { throw new NoImpl(0x787760); }
    [Rva(0x7876c0)] public override void OnEnvChangedOnDummy(Unit unit, string status) { throw new NoImpl(0x7876c0); }
    [Rva(0x787b00)] public void _DoRegisterUnit(Unit unit, string status) { throw new NoImpl(0x787b00); }
    [Rva(0x787c70)] public void _InitProvider() { throw new NoImpl(0x787c70); }
    [Rva(0x7875c0)] public void OnDestroy() { throw new NoImpl(0x7875c0); }
    [Rva(0x787dd0)] public EnvRegisterViewHitRange() { throw new NoImpl(0x787dd0); }

    public partial class ViewHitRangeProvider : Entity.IHitRangeProvider, IDisposable
    {
        public const string VIEW_HIT_RANGE_PROVIDER = "VIEW_HIT_RANGE_PROVIDER";
        public static List<GridPosition> s_sharedPos;
        public FP tileRadius;
        public TargetOptions selectedTargetOption;
        public List<string> specialAllowedTag;
        public List<string> specialUnviewedBuffKey;

        public string providerId
        {
            [Rva(0x799ea0)] get { throw new NoImpl(0x799ea0); }
        }
        [Rva(0x798c30)] public bool IsInHitRange(Entity.HitRangeOption option) { throw new NoImpl(0x798c30); }
        [Rva(0x798cf0)] public bool IsTargetIn(Entity.HitRangeOption option) { throw new NoImpl(0x798cf0); }
        [Rva(0x798e20)] public bool _CheckHitRangeWithView2Block(Entity.HitRangeOption option) { throw new NoImpl(0x798e20); }
        [Rva(0x799480)] public bool _IsGridBlockedByView2Block(TSVector2 center, FP radius, TSVector2 gridCenter) { throw new NoImpl(0x799480); }
        [Rva(0x799190)] public void _GetGridsOnLine(TSVector2 start, TSVector2 end, ref List<GridPosition> grids) { throw new NoImpl(0x799190); }
        [Rva(0x798b80)] public void Dispose() { throw new NoImpl(0x798b80); }
        [Rva(0x799e20)] public ViewHitRangeProvider() { }
        static ViewHitRangeProvider() { } // .cctor 0x799d90: static data is imported from original memory
    }
}
