using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerMultiV3Activity
    {
        public Collection collection;
        public Troop troop;
        public MatchInfo match;
        public Milestone milestone;
        public Daily daily;
        public Dictionary<string, StageInfo> stage;
        public Scene scene;
        public bool globalBan;

        [Rva(0x225bcf0)] public PlayerMultiV3Activity() { throw new NoImpl(0x225bcf0); }

        public partial class Collection
        {
            public CollectionInfo info;
            public Title title;
            public Photo photo;

            [Rva(0x22477f0)] public Collection() { throw new NoImpl(0x22477f0); }
        }

        public partial class CollectionInfo
        {
            public int finishCnt;
            public int mentorCnt;
            public int likeCnt;

            [Rva(0x52acc0)] public CollectionInfo() { }
        }

        public partial class Title
        {
            public List<string> unlock;
            public List<string> select;

            [Rva(0x22657b0)] public Title() { throw new NoImpl(0x22657b0); }
        }

        public partial class Photo
        {
            public Dictionary<string, Dictionary<string, PhotoInstance>> template;
            public Dictionary<string, Album> album;

            [Rva(0x224d450)] public Photo() { throw new NoImpl(0x224d450); }
        }

        public partial class PhotoInstance
        {
            public PhotoPlayerInfo players;
            public List<PhotoCharInfo> chars;
            public string stageId;
            public long ts;

            [Rva(0x224cfc0)] public PhotoInstance() { throw new NoImpl(0x224cfc0); }
        }

        public partial class PhotoPlayerInfo
        {
            public PhotoSelfInfo mine;
            public PhotoAssistInfo mate;

            [Rva(0x224d210)] public PhotoPlayerInfo() { throw new NoImpl(0x224d210); }
        }

        public partial class PhotoSelfInfo
        {
            public List<string> title;

            [Rva(0x224d3c0)] public PhotoSelfInfo() { throw new NoImpl(0x224d3c0); }
        }

        public partial class PhotoAssistInfo : Torappu.UI.IPlayerStatus
        {
            public string uid;
            public bool sameChannel;
            public List<string> title;
            public string nickName;
            public AvatarInfo avatar;
            public string secretary;
            public string secretarySkinId;
            public bool secretarySkinSp;
            public int level;
            public string nameCardSkinId;
            public int nameCardSkinTmpl;

            [Rva(0x224cde0)] public AvatarInfo GetAvatarInfo() { throw new NoImpl(0x224cde0); }
            [Rva(0x224ce40)] public string GetSecretarySkinId() { throw new NoImpl(0x224ce40); }
            [Rva(0x224cea0)] public bool GetSecretarySkinSp() { throw new NoImpl(0x224cea0); }
            [Rva(0x224cf00)] public PhotoAssistInfo() { throw new NoImpl(0x224cf00); }
        }

        public partial class PhotoCharInfo
        {
            public string charId;
            public string currentTmpl;
            public string skinId;
            public int slotIdx;
            public int frame;
            public bool flip;

            [Rva(0x52acc0)] public PhotoCharInfo() { }
        }

        public partial class Album
        {
            public bool commit;
            public Dictionary<string, string> slot;

            [Rva(0x22461c0)] public Album() { throw new NoImpl(0x22461c0); }
        }

        public partial class Troop
        {
            public TroopBuff buff;
            public Dictionary<string, Squad> squads;

            [Rva(0x2265f50)] public Troop() { throw new NoImpl(0x2265f50); }
        }

        public partial class TroopBuff
        {
            public List<string> unlock;
            public int coin;
            public int star;

            [Rva(0x52acc0)] public TroopBuff() { }
        }

        public partial class Squad
        {
            public List<SquadItem> prefer;
            public List<SquadItem> backup;
            public string buffId;

            [Rva(0x52acc0)] public Squad() { }
        }

        public partial class SquadItem : PlayerSquadMemberProto
        {
            public int innerInstId;

            [Rva(0x2263f90)] public SquadItem() { throw new NoImpl(0x2263f90); }
        }

        public partial class StageInfo
        {
            public int star;
            public long exScore;
            public int matchTimes;
            public int startTimes;
            public int finishTimes;

            [Rva(0x52acc0)] public StageInfo() { }
        }

        public partial class MatchInfo
        {
            public long bannedUntilTs;
            public List<string> lastModeList;
            public ActMultiV3MatchPosType lastMentorType;
            public int lastReverse;

            [Rva(0x52acc0)] public MatchInfo() { }
        }

        public partial class Milestone
        {
            public int point;
            public List<string> got;

            [Rva(0x52acc0)] public Milestone() { }
        }

        public partial class Daily
        {
            public int process;
            public int state;

            [Rva(0x52acc0)] public Daily() { }
        }

        public partial class Scene
        {
            public List<string> lastMate;

            [Rva(0x52acc0)] public Scene() { }
        }
    }
}
