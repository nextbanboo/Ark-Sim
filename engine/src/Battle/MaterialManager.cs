using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MaterialManager : SingletonMonoBehaviour<MaterialManager>
{
    public Dictionary<MaterialKey, Material> m_materialMap;
    public Dictionary<Material, DG.Tweening.Tween> m_tweenMap;

    [Rva(0xb7c760)] public Material GetMaterial(Material source, string instanceKey) { if(string.IsNullOrEmpty(instanceKey))return source;var key=new MaterialKey{instanceKey=instanceKey,prototype=source};if(m_materialMap.TryGetValue(key,out var mat)) return mat;mat=new Material(source);m_materialMap.Add(key,mat);return mat; }
    [Rva(0xb7cec0)] public bool TryGetMaterialOrNewFromShader(Shader shader, MaterialKey key, out Material result) { throw new NoImpl(0xb7cec0); }
    [Rva(0xb7ccf0)] public DG.Tweening.Tween StartExclusiveTween(Func<Material, DG.Tweening.Tween> factory, Material source, string instanceKey) { throw new NoImpl(0xb7ccf0); }
    [Rva(0xb7cb90)] public DG.Tweening.Tween StartExclusiveTween(Func<Material, DG.Tweening.Tween> factory, Material material) { throw new NoImpl(0xb7cb90); }
    [Rva(0xb7c500)] public bool FinishExclusiveTween(Material source, string instanceKey) { throw new NoImpl(0xb7c500); }
    [Rva(0xb7c670)] public bool FinishExclusiveTween(Material material) { throw new NoImpl(0xb7c670); }
    [Rva(0xb7c900)] public override void OnDestroy() { throw new NoImpl(0xb7c900); }
    [Rva(0xb7d030)] public MaterialManager() { throw new NoImpl(0xb7d030); }

    public partial struct MaterialKey
    {
        public Material prototype;
        public string instanceKey;

        [Rva(0xb7c4c0)] public static MaterialKey Of(Material prototype, string instanceKey) { throw new NoImpl(0xb7c4c0); }
    }
}
