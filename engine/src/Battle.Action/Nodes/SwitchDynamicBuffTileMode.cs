using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchDynamicBuffTileMode : ActionNode
    {
        public Operation _operation;
        public int _modeIndex;
        public string _decBbKey;
        public bool _useSwitchResult;
        public bool _specifyTileType;
        public TileType _tileType;
        public bool _useOwnerRootTile;

        public bool specifyTileType
        {
            [Rva(0x11effe0)] get { return _specifyTileType; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11eff80)] get { return SourceType.ALL; }
        }
        [Rva(0x11efab0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(snapshot.tile==null&&!_useOwnerRootTile)return false;var t=(_useOwnerRootTile?snapshot.buff.owner.rootTile:snapshot.tile) as DynamicBuffTile;if(t==null)return false;if(_specifyTileType&&_tileType==TileType.REED_TILE&&t is not ReedTile)return false;bool r=true;int dec=1;switch((int)_operation){case 0:r=t.SwitchMode(m=>(m+1)%2);break;case 1:r=t.SwitchMode(m=>_modeIndex);break;case 2:if(!string.IsNullOrEmpty(_decBbKey))dec=blackboard.GetIntOrDefault(_decBbKey,1,true);r=t.SwitchMode(m=>Math.Max(m-dec,0));break;}return !_useSwitchResult||r; }
        [Rva(0x11efef0)] public SwitchDynamicBuffTileMode() { throw new NoImpl(0x11efef0); }
        [Rva(0x5309c0)] public int _Execute_b__13_1(int modeIndex) { return _modeIndex; }

        public enum Operation
        {
            FLIP_BOOL = 0,
            INDEX = 1,
            DEC_INDEX = 2,
        }

        public enum TileType
        {
            REED_TILE = 0,
        }
    }
}
