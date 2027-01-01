using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class ChainedSelectorUtil
{
    [Rva(0xa6bde0)] public static Entity FindNearestTarget(List<Entity> targets, Vector2 center, List<Entity> chosen, bool allowRepetitionIfNoTarget) { int i=GetNearestTargetIndex(targets,center,chosen,allowRepetitionIfNoTarget);return i>=0&&i<(targets?.Count??0)?targets[i]:null; }
    [Rva(0xa6bea0)] public static int GetNearestTargetIndex(List<Entity> targets, Vector2 center, List<Entity> chosen, bool allowRepetitionIfNoTarget) { if((targets?.Count??0)==0)return -1;bool repeat=allowRepetitionIfNoTarget;if(repeat)for(int j=0,n=targets.Count;j<n;j++)if(!chosen.Contains(targets[j])){repeat=false;break;}float best=float.MaxValue;int ix=-1;for(int i=0,n=targets.Count;i<n;i++){var e=targets[i];if(e==null||!e.alive||chosen.Contains(e)&&(!repeat||e==chosen[chosen.Count-1]))continue;var v=e.mapPosition;float x=v.x-center.x,y=v.y-center.y,d=y*y+x*x;if(ix<0||MathUtil.LT(d,best)||MathUtil.Equals(d,best)&&(MathUtil.GT(e.hatred,targets[ix].hatred)||MathUtil.Equals(e.hatred,targets[ix].hatred)&&e.instanceUid<targets[ix].instanceUid)){ix=i;best=d;}}return ix; }
}
