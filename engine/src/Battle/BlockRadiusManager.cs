using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BlockRadiusManager
{
    [Rva(0xb1c500)] public virtual bool HookBlockRadius(IBlocker iBlocker) { if (iBlocker == null || (int)iBlocker.blockMode != 1) return false; return !MathUtil.Equals(iBlocker.asEntity.attributes.GetValue(AttributeType.BLOCK_RADIUS_SCALE), iBlocker.defaultBlockRadiusScale); }
    [Rva(0xb1c450)] public virtual float GetBlockRadius(IBlocker iBlocker) { if (iBlocker != null && (int)iBlocker.blockMode == 1) return (float)iBlocker.asEntity.attributes.GetValue(AttributeType.BLOCK_RADIUS_SCALE) * 0.8944f; return 0.7071f; }
    [Rva(0xb1c370)] public virtual Torappu.Battle.TPhysic2D.TCircle GetBlockCircle(IBlocker character) { throw new NoImpl(0xb1c370); }
    [Rva(0xb1c400)] public virtual Torappu.Battle.TPhysic2D.TCircle GetBlockCircle(IBlocker character, Vector2 centerPara) { throw new NoImpl(0xb1c400); }
    [Rva(0x52acc0)] public BlockRadiusManager() { }
}
