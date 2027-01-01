using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class PeriodModifySharedDataBbTalent : CardHoldTalent
{
    public float _period;
    public string _valueKey;
    public string _addKey;
    public string _maxKey;
    public string _initKey;

    [Rva(0xa036a0)] public override Torappu.Battle.UI.UICardEffectHolder.CardEffectPlugin CreateCardEffectPlugin(Character character, CardHoldDataModifier modifier) { throw new NoImpl(0xa036a0); }
    [Rva(0xa03960)] public override CardHoldDataModifier CreateHoldDataModifier(Character character) { throw new NoImpl(0xa03960); }
    [Rva(0xa03de0)] public PeriodModifySharedDataBbTalent() { throw new NoImpl(0xa03de0); }

    public partial class SharedDataBbModifier : CardHoldDataModifier
    {
        public BattleCharacterData.SharedData m_sharedData;
        public PeriodicTimer m_periodTimer;
        public SharedDataBbModifierParam m_param;

        public float valueRatio { get; set; }
        [Rva(0xa07470)] public void SetData(Character character, SharedDataBbModifierParam param) { throw new NoImpl(0xa07470); }
        [Rva(0xa071a0)] public override void OnTick(Deck.Card card, FP deltaTime) { throw new NoImpl(0xa071a0); }
        [Rva(0xa07610)] public void _DoModifySharedData() { throw new NoImpl(0xa07610); }
        [Rva(0xa07710)] public SharedDataBbModifier() { throw new NoImpl(0xa07710); }

        public partial struct SharedDataBbModifierParam
        {
            public float period;
            public float initValue;
            public float addValue;
            public float maxValue;
            public string valueKey;

        }
    }
}
