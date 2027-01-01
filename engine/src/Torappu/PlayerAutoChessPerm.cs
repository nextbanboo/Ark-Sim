using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerAutoChessPerm
{
    public Dictionary<string, int> band;
    public Dictionary<string, int> trainingModeFin;
    public ShopInfo shop;
    public Dictionary<string, SeasonInfo> seasons;
    public string latestVersion;
    public string skinSelect;
    public Dictionary<string, AutoChessSkinItem> skins;
    public bool globalBan;

    [Rva(0x2250dd0)] public PlayerAutoChessPerm() { throw new NoImpl(0x2250dd0); }

    public partial class TeamInfo
    {
        public string teamId;
        public string serverAddress;
        public string serverToken;

        [Rva(0x52acc0)] public TeamInfo() { }
    }

    public partial class SeasonInfo
    {
        public string versionId;
        public Dictionary<string, PlayerActivity.PlayerActAutoChessActivity.AutoChessSquadSlot> chessSquad;
        public Dictionary<string, PlayerActivity.PlayerActAutoChessActivity.Mode> mode;
        public Dictionary<string, PlayerActivity.PlayerActAutoChessActivity.BandElem> band;
        public long protectTs;
        public int trophyNum;
        public TeamInfo team;
        public PlayerActivity.PlayerActAutoChessActivity.MatchInfo match;
        public PlayerActivity.PlayerActAutoChessActivity.Scene scene;
        public int farmCoin;
        public bool soldOut;
        public MissionPointInfo missionPoint;

        [Rva(0x2263480)] public SeasonInfo() { throw new NoImpl(0x2263480); }

        public partial class MissionPointInfo
        {
            public int point;
            public List<string> recv;

            [Rva(0x224b960)] public MissionPointInfo() { throw new NoImpl(0x224b960); }
        }
    }
}
