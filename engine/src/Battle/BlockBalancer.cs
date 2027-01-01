using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class BlockBalancer
{
    public const float MIN_DIST_BTW_BLOCKEES_SQR = 0.0100000007f;
    public const float CLOSE_DIST_BTW_BLOCKEERS = 0.400000006f;
    public const float CLOSE_DIST_BTW_BLOCKEES_SQR = 0.160000011f;
    public const float MERGE_FACTOR_OF_SEPARATION = 0.200000003f;

    [Rva(0xb70ec0)] public static Vector2 CalculateBlockOffset(IList<Enemy> blockees, Enemy target, IBlocker source) {
        var offset = target.mapPosition - source.mapPosition;
        float min = source.minBlockDistToTarget;
        if (offset.sqrMagnitude < min * min)
            offset = offset.normalized * min;
        var proposed = offset + source.mapPosition;
        for (int i = 0; i < blockees.Count; ++i)
        {
            if (!((proposed - blockees[i].stableBlockPosition).sqrMagnitude < MIN_DIST_BTW_BLOCKEES_SQR))
                continue;
            var separation = Vector2.zero;
            for (int j = 0; j < blockees.Count; ++j)
            {
                var diff = proposed - blockees[j].stableBlockPosition;
                float d2 = diff.sqrMagnitude;
                if (d2 < MIN_DIST_BTW_BLOCKEES_SQR)
                {
                    var radial = blockees[j].stableBlockPosition - source.mapPosition;
                    separation += new Vector2(radial.y, -radial.x).normalized;
                }
                else if (!(CLOSE_DIST_BTW_BLOCKEES_SQR <= d2))
                    separation = diff.normalized * (CLOSE_DIST_BTW_BLOCKEERS - diff.magnitude) * 50f + separation;
            }
            var direction = (separation.normalized * MERGE_FACTOR_OF_SEPARATION + offset).normalized;
            return offset.magnitude * direction;
        }
        return offset;
    }
}
