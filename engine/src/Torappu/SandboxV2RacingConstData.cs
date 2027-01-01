using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RacingConstData
{
    public List<string> attributeNameList;
    public List<int> racerMaxValue;
    public float bagFullHintPercent;
    public float tempBagFullHintPercent;
    public string bagName;
    public string tempBagName;
    public string bagEmptyLeftDesc;
    public string bagEmptyRightDesc;
    public string tempBagEmptyLeftDesc;
    public string tempBagEmptyRightDesc;
    public string bornTalentIconId;
    public string bornTalentTitle;
    public string learnedTalentIconId;
    public string learnedTalentTitle;
    public string talentEmptyDesc;
    public string slugItemId;
    public float racingHpFactor;
    public float racingSpeedFactor;
    public float racingAccelerationFactor;
    public float recoverMoveSpeed;
    public float recoverHpFactor;
    public float bleedingFactor;
    public float maxSteeringFactor;
    public float steeringMassLevelFactor;
    public float steeringMoveSpeedFactor;
    public float safeAngleCos;
    public float safeCollisionForceLevel;
    public float tileCollisionFactor;
    public List<float> collisionForceSector;
    public List<float> collisionForceLevel;
    public List<float> collisionSpeedLoss;
    public List<float> collisionHpLoss;
    public List<float> tileCollisionSpeedLoss;
    public List<float> tileCollisionHpLoss;
    public List<float> autoUseItemTimeRange;
    public float recoverAcceleration;

    [Rva(0x2576f60)] public SandboxV2RacingConstData() { throw new NoImpl(0x2576f60); }
}
