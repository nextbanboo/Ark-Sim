using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Thorn2CardTalent : CardHoldTalent
{
    public int _passableCnt;
    public MotionMode _motion;
    public int m_passableCnt;

    [Rva(0xa0b600)] public override void AssignData(TalentData data, Unit owner, UnitDataFlowConfig.Delta modifier) { throw new NoImpl(0xa0b600); }
    [Rva(0xa0b780)] public override CardHoldDataModifier CreateHoldDataModifier(Character character) { throw new NoImpl(0xa0b780); }
    [Rva(0xa0b6f0)] public override Torappu.Battle.UI.UICardEffectHolder.CardEffectPlugin CreateCardEffectPlugin(Character character, CardHoldDataModifier modifier) { return null; }
    [Rva(0xa0b850)] public Thorn2CardTalent() { throw new NoImpl(0xa0b850); }

    public partial class Thorn2TileDatas : Torappu.Battle.Abilities.CharacterSharedTileAuraAbility.ChoseTileDatas
    {
        public ObjectPtr<Thorn2ExtraProjectile> currentExtraProjectile { get; set; }
        [Rva(0xa0b8b0)] public Thorn2TileDatas() { throw new NoImpl(0xa0b8b0); }
    }

    public partial class Thorn2CardModifier : CardHoldDataModifier
    {
        public int m_passableCnt;
        public MotionMode m_motion;
        public Character m_owner;
        public TileStatus[,] m_passableCntMapsRow;
        public TileStatus[,] m_passableCntMapsCol;
        public List<Tile> m_tilesRow;
        public List<Tile> m_tilesCol;
        public Dictionary<Vector2, Vector2> m_collidersRow;
        public Dictionary<Vector2, Vector2> m_collidersCol;
        public Thorn2TileDatas cardTileData;
        public List<Tile> m_tempTile;

        [Rva(0xa0b3c0)] public Thorn2CardModifier(int passableCnt, MotionMode motion, Character unit) { throw new NoImpl(0xa0b3c0); }
        [Rva(0xa091f0)] public override void OnTick(Deck.Card card, FP deltaTime) { }
        [Rva(0xa09270)] public void PreproccesssTileInfo() { throw new NoImpl(0xa09270); }
        [Rva(0xa09df0)] public void _CheckTileValidRow(int height, int width) { throw new NoImpl(0xa09df0); }
        [Rva(0xa099a0)] public void _CheckTileValidCol(int height, int width) { throw new NoImpl(0xa099a0); }
        [Rva(0xa0a250)] public void _SetTilesCollider() { throw new NoImpl(0xa0a250); }
        protected Thorn2CardModifier() { } // Placeholder: for subclasses and for loading snapshots

        public enum TileStatus
        {
            NONE = 0,
            VALID = 1,
            INVALID = 2,
        }
    }
}
