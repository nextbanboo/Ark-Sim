using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class StationManageConstData
    {
        public string cantWorkToastNoTiredChar;
        public string cantWorkToastNoAvailQueue;
        public string cantWorkToastNoNeed;
        public string cantRestToastNoTiredChar;
        public string cantRestToastNoAvailDorm;
        public string workBatchToast;
        public string restBatchToast;
        public string roomNoAvailQueueToast;
        public string cantUseNoPerson;
        public string cantUseWorking;
        public string queueCleared;
        public long updateTime;
        public long dormLockUpdateTime;

        [Rva(0x52acc0)] public StationManageConstData() { }
    }
}
