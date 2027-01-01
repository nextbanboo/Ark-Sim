using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class AnimationStateData
{
    public SkeletonData skeletonData;
    public Dictionary<AnimationPair, float> animationToMixTime;
    public float defaultMix;

    public SkeletonData SkeletonData
    {
        [Rva(0x52e660)] get { return skeletonData; }
    }
    public float DefaultMix
    {
        [Rva(0x9818b0)] get { return defaultMix; }
        [Rva(0xb024f0)] set { defaultMix = value; }
    }
    [Rva(0x64271d0)] public AnimationStateData(SkeletonData skeletonData) { animationToMixTime=new Dictionary<AnimationPair,float>(AnimationPairComparer.Instance); if(skeletonData==null)throw new ArgumentNullException("skeletonData","skeletonData cannot be null."); this.skeletonData=skeletonData; }
    [Rva(0x6426df0)] public void SetMix(string fromName, string toName, float duration) { throw new NoImpl(0x6426df0); }
    [Rva(0x6427010)] public void SetMix(Animation from, Animation to, float duration) { throw new NoImpl(0x6427010); }
    [Rva(0x6426c40)] public float GetMix(Animation from, Animation to) { if (from == null) throw new ArgumentNullException("from", "from cannot be null."); if (to == null) throw new ArgumentNullException("to", "to cannot be null."); return animationToMixTime.TryGetValue(new AnimationPair(from,to), out float time) ? time : defaultMix; }
    protected AnimationStateData() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct AnimationPair
    {
        public Animation a1;
        public Animation a2;

        [Rva(0x59e520)] public AnimationPair(Animation a1, Animation a2) : this() { this.a1 = a1; this.a2 = a2; }
        [Rva(0x6426be0)] public override string ToString() { throw new NoImpl(0x6426be0); }
    }

    public partial class AnimationPairComparer : IEqualityComparer<AnimationPair>
    {
        public static AnimationPairComparer Instance;

        [Rva(0x4c10740)] bool IEqualityComparer<AnimationPair>.Equals(AnimationPair x, AnimationPair y) { return x.a1 == y.a1 && x.a2 == y.a2; }
        [Rva(0x6426ad0)] int IEqualityComparer<AnimationPair>.GetHashCode(AnimationPair obj) { return unchecked(obj.a1.GetHashCode() * 33) ^ obj.a2.GetHashCode(); }
        [Rva(0x52acc0)] public AnimationPairComparer() { /* Base object constructor. */ }
        static AnimationPairComparer() { } // .cctor 0x6426b60: static data is imported from original memory
    }
}
