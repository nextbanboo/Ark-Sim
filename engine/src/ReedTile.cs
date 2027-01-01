using System;
using System.Collections;
using System.Collections.Generic;
using CollectionExtensions = Torappu.CollectionExtensions;
using UnityEngine;
using Torappu.Battle.Action;
using Torappu;
using Torappu.Battle;

public partial class ReedTile : DynamicBuffTileFixed, IUpdateable
{
    public string _igniteDurationKey;
    public string _extinctDurationKey;
    public string _coolDownDurationKey;
    public Torappu.Battle.Range _reedRange;
    public string[] _igniteEffectGroup;
    public int m_currIgniteEffectIndex;
    public ReedTileTicker m_igniteTicker;
    public ReedTileTicker m_extinctTicker;
    public ReedTileTicker m_coolDownTicker;
    public bool m_canIgniteOtherTiles;
    public List<ReedTile> m_surroundTiles;

    [Rva(0x54b890)] public override void Init(TileData tileData, GridPosition pos) { throw new NoImpl(0x54b890); }
    [Rva(0x54bdb0)] public override void OnCharacterEnter(Character newChar, Character oldChar) { base.OnCharacterEnter(newChar, oldChar); if (modeIndex == 0) m_igniteTicker.isValid = false; if (modeIndex == 1) _UpdateTickersInIgniteMode(true); }
    [Rva(0x54bed0)] public override void OnCharacterLeave(Character character) { base.OnCharacterLeave(character); if (modeIndex == 1) _UpdateTickersInIgniteMode(false); }
    [Rva(0x54c110)] public override void OnSwitchMode(int mode)
    {
        base.OnSwitchMode(mode);
        _ResetAllTicker();
        if (mode == 1) _UpdateTickersInIgniteMode(GetCharacter() != null);
        else if (mode == 2) m_coolDownTicker.isValid = true;
    }
    [Rva(0x54bf80)] public void OnFixedUpdate(FP fixedDeltaTime)
    {
        m_igniteTicker.OnTick(fixedDeltaTime);
        m_extinctTicker.OnTick(fixedDeltaTime);
        m_coolDownTicker.OnTick(fixedDeltaTime);
        if (m_igniteTicker.isReady && m_canIgniteOtherTiles) _igniteSurroundReedTiles();
        if (m_extinctTicker.isReady) SwitchMode(2);
        if (m_coolDownTicker.isReady) SwitchMode(0);
        if (_modeIndex == 1) _UpdateIgniteEffect();
    }
    [Rva(0x54d060)] public void _igniteSurroundReedTiles() { for (int i = 0; i < CollectionExtensions.SafeCount(m_surroundTiles); i++) if (_ValidateTile(m_surroundTiles[i])) _SwitchToIgniteMode(m_surroundTiles[i]); }
    [Rva(0x54ceb0)] public bool _ValidateTile(ReedTile tile) { return tile != null && tile.modeIndex == 0; }
    [Rva(0x54ca30)] public void _SwitchToIgniteMode(ReedTile reedTile) { reedTile.SwitchMode(1); }
    [Rva(0x54c680)] public void _ResetAllTicker() { m_coolDownTicker.Reset(); m_extinctTicker.Reset(); m_igniteTicker.Reset(); }
    [Rva(0x54ce10)] public void _UpdateTickersInIgniteMode(bool hasCharacter) { m_extinctTicker.isValid = hasCharacter; m_igniteTicker.isValid = !hasCharacter; m_canIgniteOtherTiles = !hasCharacter; }
    [Rva(0x54c350)] public void SwitchToOriginalIgniteMode() { throw new NoImpl(0x54c350); }
    [Rva(0x54c4f0)] public void _FindSurroundReedTiles() { throw new NoImpl(0x54c4f0); }
    [Rva(0x54cb70)] public override void _UpdateEffects() { if (modeIndex == 1) _SwitchIgniteEffect(2); else base._UpdateEffects(); }
    [Rva(0x54cc10)] public void _UpdateIgniteEffect()
    {
        int i = MathUtil.FloorToInt(m_extinctTicker.remainProcess / (FP)0.3333f);
        if (i < 0) i = 0; else if (i > _igniteEffectGroup.Length - 1) i = _igniteEffectGroup.Length - 1;
        if (i != m_currIgniteEffectIndex) _SwitchIgniteEffect(i);
    }
    [Rva(0x54c7e0)] public void _SwitchIgniteEffect(int index)
    {
        for (int i = 0; i < CollectionExtensions.SafeCount(m_currentTileEffects); i++) m_currentTileEffects[i].FinishMe(false);
        m_currentTileEffects.Clear();
        var key = CollectionExtensions.SafeGet(_igniteEffectGroup, index, null);
        if (string.IsNullOrEmpty(key)) return;
        var effect = BattleController.instance.CreateEffect(key, effectHolder, null, true, 1f);
        HandleMapEffect(effect);
        if (effect == null) return;
        m_currentTileEffects.Add(effect);
        m_currIgniteEffectIndex = index;
    }
    [Rva(0x54cf90)] public ReedTile() { throw new NoImpl(0x54cf90); }

    public partial class ReedTileTicker
    {
        public bool isValid;
        public FP m_maxDuration;
        public FP m_curDuration;

        public bool isReady
        {
            [Rva(0x54b700)] get { return MathUtil.GE(m_curDuration, m_maxDuration) && isValid; }
        }
        public FP remainProcess
        {
            [Rva(0x54b790)] get { return MathUtil.Equals(m_maxDuration, (FP)0) ? (FP)0 : (FP)1 - m_curDuration / m_maxDuration; }
        }
        [Rva(0x54b640)] public ReedTileTicker(Blackboard blackboard, string durationKey, bool isValid) { throw new NoImpl(0x54b640); }
        [Rva(0x54b560)] public void OnTick(FP deltaTIme) { if (isValid) m_curDuration = m_curDuration + deltaTIme; }
        [Rva(0x54b5e0)] public void Reset() { m_curDuration = (FP)0; isValid = false; }
    }
}
