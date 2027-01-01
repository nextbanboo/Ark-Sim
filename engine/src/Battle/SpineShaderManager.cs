using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SpineShaderManager
{
    public ReplaceOptions m_replaceOptions;
    public bool m_shaderReplaced;
    public int m_flagPropertyId;
    public Shader m_defaultOriginShader;
    public ListDict<Material, Shader> m_originShaderMap;

    [Rva(0x64b2b0)] public void SynReplaceShaderInfo(ReplaceOptions options) { throw new NoImpl(0x64b2b0); }
    [Rva(0x64ad10)] public bool CheckGlobalSpineShaderReplacement(Material sharedMat, Shader originShader, out Shader replaceShader) { replaceShader = originShader; if (m_replaceOptions.replaceSpineShader == null || m_replaceOptions.type != ReplaceType.ALL || m_originShaderMap.ContainsKey(sharedMat)) return false; if (originShader == null) originShader = _FindDefaultSpineShader(); replaceShader = m_replaceOptions.replaceSpineShader; m_originShaderMap[sharedMat] = originShader; return true; }
    [Rva(0x64ae60)] public bool CheckTileSpineShaderReplacement(Vector2 tileWorldPos, Material sharedMat, Shader originShader, out Shader replaceShader, out int flagPropertyId, out float flagValue) { replaceShader=originShader; flagPropertyId=0; flagValue=0; if(m_replaceOptions.replaceSpineShader==null || m_replaceOptions.type!=ReplaceType.TILE_BASED) return false; flagPropertyId=m_flagPropertyId; flagValue=_CheckSpineInTilePos(tileWorldPos)?1f:-1f; if(m_originShaderMap.ContainsKey(sharedMat)) return false; if(originShader==null) originShader=_FindDefaultSpineShader(); replaceShader=m_replaceOptions.replaceSpineShader; m_originShaderMap[sharedMat]=originShader;return true; }
    [Rva(0x64b1f0)] public void ResetSpineShader(Material sharedMat) { if (m_shaderReplaced && m_originShaderMap.ContainsKey(sharedMat)) { sharedMat.shader=m_originShaderMap[sharedMat]; m_originShaderMap.Remove(sharedMat); } }
    [Rva(0x64b010)] public void ResetAllSpineShaders() { throw new NoImpl(0x64b010); }
    [Rva(0x64b3d0)] public bool _CheckSpineInTilePos(Vector2 spineTilePos) { throw new NoImpl(0x64b3d0); }
    [Rva(0x64b710)] public Shader _FindDefaultSpineShader() { throw new NoImpl(0x64b710); }
    [Rva(0x64b7a0)] public SpineShaderManager() { throw new NoImpl(0x64b7a0); }

    public enum ReplaceType
    {
        ALL = 0,
        TILE_BASED = 1,
    }

    public partial struct ReplaceOptions
    {
        public ReplaceType type;
        public Shader replaceSpineShader;
        public string flagPropertyName;
        public IList<Vector2> tilePosList;

    }
}
