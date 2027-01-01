using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Tiles;

public partial class UniformRandomTrigger : Tile.Behaviour
{
    public const string BLACKBOARD_KEY_CD_MIN = "cd_min";
    public const string BLACKBOARD_KEY_CD_MAX = "cd_max";
    public float _preDelay;
    public string _preDelayEffect;
    public float _defaultInterval;
    public float m_minCd;
    public float m_maxCd;

    [Rva(0xe63b60)] public override void Init(Tile tile) { base.Init(tile); if (blackboard == null) { m_minCd = 1f; m_maxCd = 1f; return; } m_minCd = blackboard.GetFloatOrDefault(BLACKBOARD_KEY_CD_MIN, _defaultInterval, true); m_maxCd = Mathf.Max(m_minCd, blackboard.GetFloatOrDefault(BLACKBOARD_KEY_CD_MAX, _defaultInterval, true)); }
    [Rva(0xe63d40)] public override void OnGameStart() { base.OnGameStart(); if (BattleController.hasInstance && BattleController.instance.gameMode != null && BattleController.instance.gameMode.shouldExternallyDriveTileTriggers) return; BattleController.StartBattleCoroutine(this, _DoTrigProcess()); }
    [Rva(0xe63ca0)] public override void OnGameOver(BattleController.GameResult result) { base.OnGameOver(result); BattleController.StopAllBattleCoroutines(this, true); }
    [Rva(0xe63fc0)] public void StartTrig() { BattleController.StopAllBattleCoroutines(this, true); BattleController.StartBattleCoroutine(this, _DoTrigProcess()); }
    [Rva(0xe64060)] public void StopTrig() { BattleController.StopAllBattleCoroutines(this, true); }
    [Rva(0xe63f00)] public override void PreloadAssets() { throw new NoImpl(0xe63f00); }
    [Rva(0xe640f0)] public IEnumerator _DoTrigProcess() { return new __DoTrigProcess_d__13(0) { __4__this = this }; }
    [Rva(0xe641a0)] public UniformRandomTrigger() { _preDelay = -1f; _defaultInterval = 1f; }

    public sealed partial class __DoTrigProcess_d__13 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public UniformRandomTrigger __4__this;
        public float _secondPeriod_5__2;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoTrigProcess_d__13(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xe63860)] public bool MoveNext() { 
            var t = __4__this;
            switch (__1__state)
            {
                case 0: __1__state = -1; break;
                case 1: __1__state = -1; goto pre;
                case 2: case 3: __1__state = -1; t.TrigTile(); break;
                default: return false;
            }
            if (BattleController.instance.isFinished) return false;
            float time = BattleController.randomImp.Range(t.m_minCd, t.m_maxCd);
            if (!MathUtil.GE(t._preDelay, 0f)) { __2__current = AsyncUtil.WaitForFixedSeconds(time); __1__state = 3; return true; }
            _secondPeriod_5__2 = t._preDelay <= time ? t._preDelay : time;
            if (MathUtil.GT(time - _secondPeriod_5__2, 0f)) { __2__current = AsyncUtil.WaitForFixedSeconds(time - _secondPeriod_5__2); __1__state = 1; return true; }
        pre:
            if (!string.IsNullOrEmpty(t._preDelayEffect)) BattleController.instance.CreateEffectAtMapPos(t._preDelayEffect, t.tile.mapPositionV3, null, 1f);
            __2__current = AsyncUtil.WaitForFixedSeconds(_secondPeriod_5__2); __1__state = 2; return true;
        }
        [Rva(0xe63b10)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoTrigProcess_d__13() { } // Placeholder: for subclasses and for loading snapshots
    }
}
